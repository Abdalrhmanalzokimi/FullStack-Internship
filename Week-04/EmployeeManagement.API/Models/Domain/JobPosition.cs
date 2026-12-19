namespace EmployeeManagement.API.Models.Domain
{
    public class JobPosition
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public List<Employee> Employees { get; set; } = new();
    }
}