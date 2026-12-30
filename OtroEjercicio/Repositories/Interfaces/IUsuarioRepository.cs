using OtroEjercicio.Models;

namespace OtroEjercicio.Repositories.Interdaces
{
    public interface IUsuarioRepository
    {
        Task<int> RegistrarAsync(string nombreUsuario, string contrasenaHash);
        Task<Usuario?> ObtenerPorNombreAsync(string nombreUsuario);
    }
}