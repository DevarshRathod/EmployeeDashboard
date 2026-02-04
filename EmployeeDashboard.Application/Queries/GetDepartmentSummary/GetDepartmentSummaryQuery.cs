using MediatR;
using EmployeeDashboard.Application.DTOs;

namespace EmployeeDashboard.Application.Queries.GetDepartmentSummary
{
    public record GetDepartmentSummaryQuery() : IRequest<List<DepartmentSummaryDto>>;
}
