using Dapper;
using MediatR;
using System.Text;
using EmployeeDashboard.Application.DTOs;
using EmployeeDashboard.Domain.Interfaces;

namespace EmployeeDashboard.Application.Queries.GetEmployeesPaged
{
    public class GetEmployeesPagedHandler(IDbConnectionFactory connectionFactory) : IRequestHandler<GetEmployeesPagedQuery, PagedResult<EmployeeDto>>
    {
        private readonly IDbConnectionFactory _connectionFactory = connectionFactory;

        // Whitelist to prevent SQL injection
        private static readonly HashSet<string> AllowedSortColumns =
        [
            "FirstName",
            "LastName",
            "Email",
            "HireDate",
            "Salary"
        ];

        public async Task<PagedResult<EmployeeDto>> Handle(GetEmployeesPagedQuery request, CancellationToken cancellationToken)
        {
            #region Base Query

            var sql = new StringBuilder(@"
                SELECT 
                    EmployeeId,
                    FirstName,
                    LastName,
                    Email,
                    HireDate,
                    Salary,
                    COUNT(*) OVER() AS TotalRecords
                FROM Employees
                WHERE DepartmentId = @DepartmentId
            ");

            #endregion

            #region Search Query

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                sql.Append(@"
                    AND (
                        FirstName LIKE @Search
                        OR LastName LIKE @Search
                        OR Email LIKE @Search
                    )
                ");
            }

            #endregion

            var sortColumn = AllowedSortColumns.Contains(request.SortColumn ?? "")
                ? request.SortColumn
                : "FirstName";

            var sortDirection = request.SortDirection?.ToUpper() == "DESC"
                ? "DESC"
                : "ASC";

            sql.Append($" ORDER BY {sortColumn} {sortDirection} ");
            sql.Append(" OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY ");

            using var connection = _connectionFactory.CreateConnection();

            var rows = await connection.QueryAsync<dynamic>(
                sql.ToString(),
                new
                {
                    request.DepartmentId,
                    Search = $"%{request.Search}%",
                    Offset = (request.Page - 1) * request.PageSize,
                    request.PageSize
                }
            );

            var list = rows.Select(r => new EmployeeDto
            {
                EmployeeId = r.EmployeeId,
                FirstName = r.FirstName,
                LastName = r.LastName,
                Email = r.Email,
                HireDate = r.HireDate,
                Salary = r.Salary
            }).ToList();

            int totalRecords = rows.Any()
                ? (int)rows.First().TotalRecords
                : 0;

            return new PagedResult<EmployeeDto>
            {
                Items = list,
                TotalRecords = totalRecords
            };
        }


    }
}
