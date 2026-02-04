using Dapper;
using EmployeeDashboard.Domain.Entities;
using EmployeeDashboard.Domain.Interfaces;

namespace EmployeeDashboard.Infrastructure.Repositories
{
    public class DepartmentRepository(IDbConnectionFactory connectionFactory) : IDepartmentRepository
    {
        private readonly IDbConnectionFactory _connectionFactory = connectionFactory;

        public async Task<IEnumerable<Department>> GetAllAsync()
        {
            const string sql = """
                SELECT DepartmentId, DepartmentName, LocationId
                FROM Departments
            """;

            using var connection = _connectionFactory.CreateConnection();
            return await connection.QueryAsync<Department>(sql);
        }
    }
}
