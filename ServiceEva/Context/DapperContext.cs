
using System.Data.SqlClient;

namespace CognyWorkerServiceService.Context
{
    public class DapperContext
    {
        private readonly string? _connectionString;
        public DapperContext(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DbConnection");
        }

        public SqlConnection CreateConnection() => new(_connectionString);
    }
}
