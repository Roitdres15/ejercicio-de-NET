using Dapper;
using OtroEjercicio.Models;
using OtroEjercicio.Repositories.Interdaces;
using System.Data;

namespace OtroEjercicio.Repositories.Implementations
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly IDbConnection _db;

        public UsuarioRepository(IDbConnection db)
        {
            _db = db;
        }

        public Task<int> RegistrarAsync(string nombreUsuario, string contrasenaHash)
        {
            return _db.ExecuteScalarAsync<int>(
                "RegistrarUsuario",
                new
                {
                    NombreUsuario = nombreUsuario,
                    ContrasenaHash = contrasenaHash
                },
                commandType: CommandType.StoredProcedure);
        }

        public Task<Usuario?> ObtenerPorNombreAsync(string nombreUsuario)
        {
            return _db.QueryFirstOrDefaultAsync<Usuario>(
                "ConsultarUsuarioPorNombre",
                new { NombreUsuario = nombreUsuario },
                commandType: CommandType.StoredProcedure);
        }
    }
}