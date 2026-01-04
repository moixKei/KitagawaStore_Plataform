using app_API_proyecto.Models;

namespace app_API_proyecto.Repository.Interfaces
{
    public interface ICarrito
    {
        Task<bool> AgregarAlCarrito(int idCliente, int idProducto, int cantidad);
        Task<List<CarritoItem>> ObtenerCarrito(int idCliente);
        Task<bool> EliminarDelCarrito(int idCliente, int idProducto);
        Task<bool> VaciarCarrito(int idCliente);
        Task<bool> ActualizarCantidad(int idCliente, int idProducto, int nuevaCantidad);
    }
}
