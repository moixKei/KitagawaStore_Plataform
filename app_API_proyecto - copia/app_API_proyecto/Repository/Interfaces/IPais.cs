using app_API_proyecto.Models;

namespace app_API_proyecto.Repository.Interfaces
{
    public interface IPais
    {
        IEnumerable<Pais> GetPaises();
    }
}
