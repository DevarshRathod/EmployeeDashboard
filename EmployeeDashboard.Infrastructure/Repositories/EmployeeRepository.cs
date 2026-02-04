using Dapper;
using EmployeeDashboard.Domain.Entities;
using EmployeeDashboard.Domain.Interfaces;

namespace EmployeeDashboard.Infrastructure.Repositories
{
    public class EmployeeRepository(IDbConnectionFactory connectionFactory) : IEmployeeRepository
    {
        private readonly IDbConnectionFactory _connectionFactory = connectionFactory;

        public async Task<IEnumerable<Employee>> GetByDepartmentAsync(int departmentId)
        {
            const string sql = """
                SELECT *
                FROM Employees
                WHERE DepartmentId = @DepartmentId
            """;

            using var connection = _connectionFactory.CreateConnection();
            return await connection.QueryAsync<Employee>(
                sql,
                new { DepartmentId = departmentId }
            );
        }
    }
}
