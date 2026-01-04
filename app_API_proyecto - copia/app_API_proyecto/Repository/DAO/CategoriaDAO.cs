using app_API_proyecto.Repository.Interfaces;
using app_API_proyecto.Models;
using Microsoft.Data.SqlClient;

namespace app_API_proyecto.Repository.DAO
{
    public class CategoriaDAO : ICategoria
    {
        private readonly string cadena;
        public CategoriaDAO()
        {
            cadena = new ConfigurationBuilder().AddJsonFile("appsettings.json").
                Build().GetConnectionString("KitagawaConnection");
        }

        public IEnumerable<Categoria> GetCategorias()
        {
            List<Categoria> temporal = new List<Categoria>();
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("exec ListarCategorias", cn);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    temporal.Add(new Categoria()
                    {
                        IdCategoria =dr.GetInt32(0),
                        NomCategoria = dr.GetString(1)
                    });
                }
                dr.Close();
            }
            return temporal;
        }
    }
}
