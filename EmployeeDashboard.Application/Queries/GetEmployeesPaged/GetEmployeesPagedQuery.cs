using MediatR;
using EmployeeDashboard.Application.DTOs;

namespace EmployeeDashboard.Application.Queries.GetEmployeesPaged
{
    public record GetEmployeesPagedQuery(
        int DepartmentId,
        int Page,
        int PageSize,
        string? Search,
        string? SortColumn,
        string? SortDirection
    ) : IRequest<PagedResult<EmployeeDto>>;
}
