using app_API_proyecto.Models;
using Microsoft.AspNetCore.Identity.Data;

namespace app_API_proyecto.Repository.Interfaces
{
    public interface IUsuario
    {
        string RegistrarUsuario(RegistroRequest request);
        Usuario LoginUsuario(string correo, string contraseña);
        Usuario ObtenerUsuarioPorId(int idUsuario);
        IEnumerable<Usuario> ListarUsuarios();
        string CambiarContraseña(int idUsuario, string actual, string nueva);
    }
}
