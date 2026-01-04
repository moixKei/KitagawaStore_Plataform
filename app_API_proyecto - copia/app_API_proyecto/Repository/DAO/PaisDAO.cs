using app_API_proyecto.Models;
using Microsoft.Data.SqlClient;

namespace app_API_proyecto.Repository.DAO
{
    public class PaisDAO
    {
        private readonly string cadena;

        public PaisDAO()
        {
            cadena = new ConfigurationBuilder().AddJsonFile("appsettings.json").
                Build().GetConnectionString("KitagawaConnection");
        }

        public IEnumerable<Pais> GetPaises()
        {
            List<Pais> temporal = new List<Pais>();

            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("exec ListarPaises", cn);
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    temporal.Add(new Pais
                    {
                        IdPais = dr.GetInt32(0),
                        NomPais = dr.GetString(1)
                    });
                }

                dr.Close();
            }

            return temporal;
        }
    }
}
