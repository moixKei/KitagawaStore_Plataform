using app_API_proyecto.Models;
using app_API_proyecto.Repository.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace app_API_proyecto.Repository.DAO
{
    public class UsuarioDAO : IUsuario
    {
        private readonly string cadena;

        public UsuarioDAO()
        {
            cadena = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build()
                .GetConnectionString("KitagawaConnection");
        }
        public string CambiarContraseña(int idUsuario, string actual, string nueva)
        {
            string mensaje = "";

            using (SqlConnection cn = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand("CambiarContraseña", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                cmd.Parameters.AddWithValue("@ContraseñaActual", actual);
                cmd.Parameters.AddWithValue("@NuevaContraseña", nueva);

                try
                {
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    mensaje = "Contraseña actualizada correctamente.";
                }
                catch (Exception ex)
                {
                    mensaje = $"Error al cambiar contraseña: {ex.Message}";
                }
            }
            return mensaje;
        }

        public IEnumerable<Usuario> ListarUsuarios()
        {
            List<Usuario> usuarios = new();

            using (SqlConnection cn = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand("ListarUsuarios", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        usuarios.Add(new Usuario
                        {
                            IdUsuario = dr.GetInt32(dr.GetOrdinal("IdUsuario")),
                            Nombre = dr.GetString(dr.GetOrdinal("Nombre")),
                            Correo = dr.GetString(dr.GetOrdinal("Correo")),
                            Rol = dr.GetString(dr.GetOrdinal("Rol")),
                            FechaRegistro = dr.GetDateTime(dr.GetOrdinal("FechaRegistro")),
                            Activo = dr.GetBoolean(dr.GetOrdinal("Activo")),
                            UltimoLogin = dr["UltimoLogin"] as DateTime?,
                            Direccion = dr["Direccion"]?.ToString(),
                            Telefono = dr["Telefono"]?.ToString()
                        });
                    }
                }
            }
            return usuarios;
        }

        public Usuario LoginUsuario(string correo, string contraseña)
        {
            Usuario? usuario = null;

            using (SqlConnection cn = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand("LoginUsuario", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Correo", correo);
                cmd.Parameters.AddWithValue("@ContraseñaPlana", contraseña);

                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        usuario = new Usuario
                        {
                            IdUsuario = dr.GetInt32(dr.GetOrdinal("IdUsuario")),
                            Nombre = dr.GetString(dr.GetOrdinal("Nombre")),
                            Correo = dr.GetString(dr.GetOrdinal("Correo")),
                            Rol = dr.GetString(dr.GetOrdinal("Rol")),
                            FechaRegistro = dr.GetDateTime(dr.GetOrdinal("FechaRegistro")),
                            Direccion = dr["Direccion"]?.ToString(),
                            Telefono = dr["Telefono"]?.ToString()
                        };
                    }
                }
            }

            return usuario;
        }

        public Usuario ObtenerUsuarioPorId(int idUsuario)
        {
            Usuario? usuario = null;

            using (SqlConnection cn = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand("ObtenerUsuarioPorId", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);

                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        usuario = new Usuario
                        {
                            IdUsuario = dr.GetInt32(dr.GetOrdinal("IdUsuario")),
                            Nombre = dr.GetString(dr.GetOrdinal("Nombre")),
                            Correo = dr.GetString(dr.GetOrdinal("Correo")),
                            Rol = dr.GetString(dr.GetOrdinal("Rol")),
                            FechaRegistro = dr.GetDateTime(dr.GetOrdinal("FechaRegistro")),
                            UltimoLogin = dr["UltimoLogin"] as DateTime?,
                            Direccion = dr["Direccion"]?.ToString(),
                            Telefono = dr["Telefono"]?.ToString()
                        };
                    }
                }
            }
            return usuario;
        }

        public string RegistrarUsuario(RegistroRequest request)
        {
            string mensaje = "";

            using (SqlConnection cn = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand("RegistrarUsuario", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre", request.Nombre);
                cmd.Parameters.AddWithValue("@Correo", request.Correo);
                cmd.Parameters.AddWithValue("@ContraseñaPlana", request.Contraseña);
                cmd.Parameters.AddWithValue("@Rol", request.Rol);
                cmd.Parameters.AddWithValue("@Direccion", (object?)request.Direccion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Telefono", (object?)request.Telefono ?? DBNull.Value);

                try
                {
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    mensaje = "Usuario registrado exitosamente.";
                }
                catch (Exception ex)
                {
                    mensaje = $"Error al registrar: {ex.Message}";
                }
            }
            return mensaje;
        }
    }
}
