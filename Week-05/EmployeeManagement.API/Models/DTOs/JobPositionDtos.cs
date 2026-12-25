using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.API.Models.DTOs
{
    public class JobPositionDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
    }

    public class JobPositionCreateDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;
    }
}