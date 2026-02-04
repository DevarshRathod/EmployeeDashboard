namespace EmployeeDashboard.Domain.Entities
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public string JobId { get; set; } = string.Empty;
        public decimal Salary { get; set; }
        public int? ManagerId { get; set; }
        public int DepartmentId { get; set; }
    }
}
