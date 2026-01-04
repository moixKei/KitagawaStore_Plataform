using app_API_proyecto.Models;

namespace app_API_proyecto.Repository.Interfaces
{
    public interface IPedido
    {
        Task<int> CrearPedidoDesdeCarrito(int idCliente);
        Task<Pedido> ObtenerPedidoPorId(int idPedido);
        Task<List<Pedido>> ObtenerPedidosPorCliente(int idCliente);
        Task<List<Pedido>> ObtenerTodosLosPedidos();
        Task<bool> ActualizarEstadoPedido(int idPedido, string nuevoEstado);
        Task<bool> EliminarPedido(int idPedido);
    }
}
