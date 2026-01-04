using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace DSW_project.Models
{
    public class Producto
    {
        [Key]
        [DisplayName("ID Producto")] public int IdProducto { get; set; }

        [DisplayName("Titulo del Producto")] public string TituloProducto { get; set; }

        [DisplayName("Descripción")] public string Descripcion { get; set; }

        [DisplayName("Precio")] public decimal Precio { get; set; }

        [DisplayName("Categoría")] public int IdCategoria { get; set; }
        [DisplayName("País")] public int IdPais { get; set; }

        public Producto() { }

        public Producto(int idProducto, string tituProducto, string descripcion, decimal precio, int idCategoria, int idPais)
        {
            IdProducto = idProducto;
            TituloProducto = tituProducto;
            Descripcion = descripcion;
            Precio = precio;
            IdCategoria = idCategoria;
            IdPais = idPais;
        }
    }
}
