using app_API_proyecto.Models;

namespace app_API_proyecto.Repository.Interfaces
{
    public interface IProducto
    {
        IEnumerable<Producto> GetProductos();
        Producto GetProducto(int idProducto);
        string CreateProducto(Producto reg);
        string UpdateProducto(Producto reg);
        IEnumerable<Producto> GetProductosPorCategoria(int idCategoria);
    }
}
