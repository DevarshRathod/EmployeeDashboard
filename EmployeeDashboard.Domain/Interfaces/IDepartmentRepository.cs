using EmployeeDashboard.Domain.Entities;

namespace EmployeeDashboard.Domain.Interfaces
{
    public interface IDepartmentRepository
    {
        Task<IEnumerable<Department>> GetAllAsync();
    }
}
