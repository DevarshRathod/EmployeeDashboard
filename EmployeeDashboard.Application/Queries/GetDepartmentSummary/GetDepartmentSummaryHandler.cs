using Dapper;
using MediatR;
using EmployeeDashboard.Application.DTOs;
using EmployeeDashboard.Domain.Interfaces;

namespace EmployeeDashboard.Application.Queries.GetDepartmentSummary
{
    public class GetDepartmentSummaryHandler(IDbConnectionFactory connectionFactory, IRedisCacheService cache) : IRequestHandler<GetDepartmentSummaryQuery, List<DepartmentSummaryDto>>
    {

        #region Member Variables

        private readonly IDbConnectionFactory _connectionFactory = connectionFactory;
        private readonly IRedisCacheService _cache = cache;

        #endregion

        private const string CacheKey = "dept_employee_summary";

        public async Task<List<DepartmentSummaryDto>> Handle(
            GetDepartmentSummaryQuery request,
            CancellationToken cancellationToken)
        {
            // Try cache first
            var cachedData = await _cache.GetAsync<List<DepartmentSummaryDto>>(CacheKey);
            if (cachedData != null)
                return cachedData;

            // If not cached, query DB
            const string sql = """
                SELECT 
                    d.DepartmentId,
                    d.DepartmentName,
                    COUNT(e.EmployeeId) AS EmployeeCount
                FROM Departments d
                LEFT JOIN Employees e ON d.DepartmentId = e.DepartmentId
                GROUP BY d.DepartmentId, d.DepartmentName
                ORDER BY d.DepartmentName
            """;

            using var connection = _connectionFactory.CreateConnection();
            var result = (await connection
                .QueryAsync<DepartmentSummaryDto>(sql))
                .ToList();

            // Store in Redis (TTL = 10 minutes)
            await _cache.SetAsync(
                CacheKey,
                result,
                TimeSpan.FromMinutes(10)
            );

            return result;
        }
    }
}
