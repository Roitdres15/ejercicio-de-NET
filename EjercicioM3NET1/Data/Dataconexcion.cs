using System.Data;
using Microsoft.Data.SqlClient;
namespace EjercicioM3NET1.Data
{
    public class Dataconexcion
    {
        private readonly string _connectionString;

        public Dataconexcion(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");
        }

        public IDbConnection CreateConnection()
            => new SqlConnection(_connectionString);
    }
}
