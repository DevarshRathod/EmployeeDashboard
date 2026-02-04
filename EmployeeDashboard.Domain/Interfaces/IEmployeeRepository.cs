using EmployeeDashboard.Domain.Entities;

namespace EmployeeDashboard.Domain.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<Employee>> GetByDepartmentAsync(int departmentId);
    }
}
