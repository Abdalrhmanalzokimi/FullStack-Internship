namespace EmployeeManagement.API.Models.Domain
{
    public class Employee
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
        public int JobPositionId { get; set; }
        public JobPosition? JobPosition { get; set; }
    }
}