using System.ComponentModel;

namespace DSW_project.Models
{
    public class Categoria
    {
        [DisplayName("ID Categoria")] public int IdCategoria { get; set; }
        [DisplayName("Nombre de la Catagoria")] public string NomCategoria { get; set; }
    }
}
