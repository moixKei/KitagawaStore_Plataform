using app_API_proyecto.Models;
using app_API_proyecto.Repository.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace app_API_proyecto.Repository.DAO
{
    public class CarritoDAO : ICarrito
    {
        private readonly string _connectionString;

        public CarritoDAO(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        public Task<bool> ActualizarCantidad(int idCliente, int idProducto, int nuevaCantidad)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> AgregarAlCarrito(int idCliente, int idProducto, int cantidad)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                using (var command = new SqlCommand("AgregarAlCarrito", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@IdCliente", idCliente);
                    command.Parameters.AddWithValue("@IdProducto", idProducto);
                    command.Parameters.AddWithValue("@Cantidad", cantidad);

                    try
                    {
                        await command.ExecuteNonQueryAsync();
                        return true;
                    }
                    catch (SqlException ex) when (ex.Number == 547) // FK violation
                    {
                        return false;
                    }
                }
            }
        }

        public async Task<bool> EliminarDelCarrito(int idCliente, int idProducto)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                using (var command = new SqlCommand("EliminarProductoDelCarrito", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@IdCliente", idCliente);
                    command.Parameters.AddWithValue("@IdProducto", idProducto);

                    var affected = await command.ExecuteNonQueryAsync();
                    return affected > 0;
                }
            }
        }

        public async Task<List<CarritoItem>> ObtenerCarrito(int idCliente)
        {
            var carrito = new List<CarritoItem>();

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                using (var command = new SqlCommand("ListarCarritoPorCliente", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@IdCliente", idCliente);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            carrito.Add(new CarritoItem
                            {
                                IdCarrito = reader.GetInt32("IdCarrito"),
                                IdCliente = reader.GetInt32("IdCliente"),
                                IdProducto = reader.GetInt32("IdProducto"),
                                Producto = reader.GetString("Producto"),
                                Precio = reader.GetDecimal("Precio"),
                                Cantidad = reader.GetInt32("Cantidad"),
                                Subtotal = reader.GetDecimal("Subtotal"),
                                FechaAgregado = reader.GetDateTime("FechaAgregado")
                            });
                        }
                    }
                }
            }
            return carrito;
        }

        public async Task<bool> VaciarCarrito(int idCliente)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                using (var command = new SqlCommand("VaciarCarrito", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@IdCliente", idCliente);

                    await command.ExecuteNonQueryAsync();
                    return true;
                }
            }
        }
    }
}
