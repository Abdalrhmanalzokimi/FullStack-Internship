using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.API.Models.DTOs
{
    public class DepartmentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class DepartmentCreateDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
    }
}