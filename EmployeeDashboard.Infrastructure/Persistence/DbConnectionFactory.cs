using System.Data;
using Microsoft.Data.SqlClient;
using EmployeeDashboard.Domain.Interfaces;
using Microsoft.Extensions.Configuration;

namespace EmployeeDashboard.Infrastructure.Persistence
{
    public class DbConnectionFactory(IConfiguration configuration) : IDbConnectionFactory
    {
        private readonly IConfiguration _configuration = configuration;

        public IDbConnection CreateConnection()
        {
            return new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")
            );
        }
    }
}
