using app_API_proyecto.Models;

namespace app_API_proyecto.Repository.Interfaces
{
    public interface ICategoria
    {
        IEnumerable<Categoria> GetCategorias();
    }
}
