using app_API_proyecto.Models;
using app_API_proyecto.Repository.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace app_API_proyecto.Repository.DAO
{
    public class PedidoDAO : IPedido
    {
        private readonly string _connectionString;

        public PedidoDAO(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        public Task<bool> ActualizarEstadoPedido(int idPedido, string nuevoEstado)
        {
            throw new NotImplementedException();
        }

        public async Task<int> CrearPedidoDesdeCarrito(int idCliente)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                using (var command = new SqlCommand("GenerarPedidoDesdeCarrito", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@IdCliente", idCliente);

                    var result = await command.ExecuteScalarAsync();
                    return Convert.ToInt32(result);
                }
            }
        }

        public Task<bool> EliminarPedido(int idPedido)
        {
            throw new NotImplementedException();
        }

        public async Task<Pedido> ObtenerPedidoPorId(int idPedido)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                using (var command = new SqlCommand("ObtenerPedidoPorId", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@IdPedido", idPedido);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            var pedido = new Pedido
                            {
                                IdPedido = reader.GetInt32("IdPedido"),
                                IdCliente = reader.GetInt32("IdCliente"),
                                NombreCliente = reader.GetString("NombreCliente"),
                                Correo = reader.GetString("Correo"),
                                Direccion = reader["Direccion"]?.ToString(),
                                Telefono = reader["Telefono"]?.ToString(),
                                FechaPedido = reader.GetDateTime("FechaPedido"),
                                Total = reader.GetDecimal("Total"),
                                Estado = reader.GetString("Estado")
                            };

                            // Leer detalles
                            await reader.NextResultAsync();
                            while (await reader.ReadAsync())
                            {
                                pedido.Detalles.Add(new DetallePedido
                                {
                                    IdDetallePedido = reader.GetInt32("IdDetallePedido"),
                                    IdProducto = reader.GetInt32("IdProducto"),
                                    Producto = reader.GetString("Producto"),
                                    Cantidad = reader.GetInt32("Cantidad"),
                                    PrecioUnitario = reader.GetDecimal("PrecioUnitario"),
                                    Subtotal = reader.GetDecimal("Subtotal")
                                });
                            }

                            return pedido;
                        }
                    }
                }
            }
            return null;
        }

        public async Task<List<Pedido>> ObtenerPedidosPorCliente(int idCliente)
        {
            var pedidos = new List<Pedido>();

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                using (var command = new SqlCommand("ListarPedidosPorCliente", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@NombreCliente", ""); // Modificar si necesario

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            pedidos.Add(new Pedido
                            {
                                IdPedido = reader.GetInt32("IdPedido"),
                                IdCliente = reader.GetInt32("IdCliente"),
                                NombreCliente = reader.GetString("NombreCliente"),
                                Correo = reader.GetString("Correo"),
                                Direccion = reader["Direccion"]?.ToString(),
                                Telefono = reader["Telefono"]?.ToString(),
                                FechaPedido = reader.GetDateTime("FechaPedido"),
                                Total = reader.GetDecimal("Total"),
                                Estado = reader.GetString("Estado")
                            });
                        }
                    }
                }
            }
            return pedidos;
        }

        public Task<List<Pedido>> ObtenerTodosLosPedidos()
        {
            throw new NotImplementedException();
        }
    }
}
