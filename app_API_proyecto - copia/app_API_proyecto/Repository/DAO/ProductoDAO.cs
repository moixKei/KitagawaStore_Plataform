using app_API_proyecto.Models;
using app_API_proyecto.Repository.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace app_API_proyecto.Repository.DAO
{
    public class ProductoDAO : IProducto
    {
        private readonly string cadena;

        public ProductoDAO()
        {
            cadena = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build()
                .GetConnectionString("KitagawaConnection");
        }

        public Producto GetProducto(int idProducto)
        {
            return GetProductos().FirstOrDefault(p => p.IdProducto == idProducto);
        }

        public IEnumerable<Producto> GetProductos()
        {
            List<Producto> temporal = new List<Producto>();

            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("exec ObtenerProductos", cn);
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    temporal.Add(new Producto
                    {
                        IdProducto = dr.GetInt32(0),
                        TituloProducto = dr.GetString(1),
                        Descripcion = dr.GetString(2),
                        Precio = dr.GetDecimal(3),
                        IdCategoria = dr.GetInt32(4),  // Aquí deberías tener el ID, no solo nombre
                        IdPais = dr.GetInt32(5)        // Igual que arriba
                    });
                }

                dr.Close();
            }

            return temporal;
        }

        public string CreateProducto(Producto reg)
        {
            string mensaje = "";

            using (SqlConnection cn = new SqlConnection(cadena))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("AgregarProducto", cn);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@titulo", reg.TituloProducto);
                    cmd.Parameters.AddWithValue("@descripcion", reg.Descripcion);
                    cmd.Parameters.AddWithValue("@precio", reg.Precio);
                    cmd.Parameters.AddWithValue("@idCategoria", reg.IdCategoria);
                    cmd.Parameters.AddWithValue("@idPais", reg.IdPais);
                    cn.Open();
                    int i = cmd.ExecuteNonQuery();
                    mensaje = $"{i} producto(s) agregado(s) exitosamente.";
                }
                catch (Exception ex)
                {
                    mensaje = $"Error al agregar el producto: {ex.Message}";
                }
                finally
                {
                    cn.Close();
                }
            }

            return mensaje;
        }

        public string UpdateProducto(Producto reg)
        {
            string mensaje = "";

            using (SqlConnection cn = new SqlConnection(cadena))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("ActualizarProducto", cn);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@idProducto", reg.IdProducto);
                    cmd.Parameters.AddWithValue("@titulo", reg.TituloProducto);
                    cmd.Parameters.AddWithValue("@descripcion", reg.Descripcion);
                    cmd.Parameters.AddWithValue("@precio", reg.Precio);
                    cmd.Parameters.AddWithValue("@idCategoria", reg.IdCategoria);
                    cmd.Parameters.AddWithValue("@idPais", reg.IdPais);

                    cn.Open();
                    int i = cmd.ExecuteNonQuery();
                    mensaje = $"{i} producto(s) actualizado(s) exitosamente.";
                }
                catch (Exception ex)
                {
                    mensaje = $"Error al actualizar el producto: {ex.Message}";
                }
                finally
                {
                    cn.Close();
                }
            }

            return mensaje;
        }
        public IEnumerable<Producto> GetProductosPorCategoria(int idCategoria)
        {
            List<Producto> productos = new();

            using (SqlConnection cn = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand("ObtenerProductosPorCategoria", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idCategoria", idCategoria);

                cn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        productos.Add(new Producto
                        {
                            IdProducto = Convert.ToInt32(dr["idProducto"]),
                            TituloProducto = dr["titulo"].ToString(),
                            Descripcion = dr["descripcion"]?.ToString(), // Manejo de NULL
                            Precio = Convert.ToDecimal(dr["precio"]),
                            IdCategoria =  Convert.ToInt32(dr["idCategoria"]),
                            IdPais = Convert.ToInt32(dr["idPais"])
                        });
                    }
                }
                cn.Close();
            }
            return productos;
        }
        public string DeleteProducto(int idProducto)  // Cambiado a int
        {
            string mensaje = "";

            using (SqlConnection cn = new SqlConnection(cadena))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("EliminarProducto", cn);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idProducto", idProducto);

                    cn.Open();

                    // Ejecutar el stored procedure
                    int filasAfectadas = cmd.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        mensaje = $"Producto {idProducto} eliminado correctamente.";
                    }
                    else
                    {
                        mensaje = $"No se encontró el producto con ID {idProducto}.";
                    }
                }
                catch (SqlException ex)
                {
                    // Manejar errores específicos de SQL
                    switch (ex.Number)
                    {
                        case 208: // Invalid object name
                            mensaje = "Error: La tabla 'Producto' no existe o el nombre es incorrecto.";
                            break;
                        case 547: // FK constraint
                            mensaje = $"No se puede eliminar el producto {idProducto} porque tiene registros relacionados.";
                            break;
                        default:
                            mensaje = $"Error de base de datos: {ex.Message}";
                            break;
                    }
                }
                catch (Exception ex)
                {
                    mensaje = $"Error inesperado: {ex.Message}";
                }
                finally
                {
                    if (cn.State == System.Data.ConnectionState.Open)
                        cn.Close();
                }
            }

            return mensaje;
        }
    }
}
