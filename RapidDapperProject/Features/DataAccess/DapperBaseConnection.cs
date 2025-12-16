using Microsoft.Data.SqlClient;
using System.Data;

namespace RapidDapperProject.Features.DataAccess
{
    public abstract class DapperBaseConnection
    {
        private readonly IConfiguration _configuration;

        protected DapperBaseConnection(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected IDbConnection CreateConnection()
        {
            var connection = new SqlConnection(_configuration.GetConnectionString("RappidDapperConnectionString"));
            return connection;
        }
    }
}
