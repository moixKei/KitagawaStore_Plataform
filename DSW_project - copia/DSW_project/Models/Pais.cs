using System.ComponentModel;

namespace DSW_project.Models
{
    public class Pais
    {
        [DisplayName("ID Pais")] public int IdPais { get; set; }
        [DisplayName("Nombre del Pais")] public string NomPais { get; set; }
    }
}
