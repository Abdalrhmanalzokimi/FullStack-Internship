using EmployeeManagement.API.Data;
using EmployeeManagement.API.Models.Domain;
using EmployeeManagement.API.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly EmDbContext _context;

        public EmployeesController(EmDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetEmployees()
        {
            return await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.JobPosition)
                .Select(e => new EmployeeDto
                {
                    Id = e.Id,
                    FullName = e.FullName,
                    Email = e.Email,
                    DepartmentId = e.DepartmentId,
                    DepartmentName = e.Department != null ? e.Department.Name : string.Empty,
                    JobPositionId = e.JobPositionId,
                    JobPositionTitle = e.JobPosition != null ? e.JobPosition.Title : string.Empty
                })
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EmployeeDto>> GetEmployee(int id)
        {
            var employee = await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.JobPosition)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null)
            {
                return NotFound();
            }

            return new EmployeeDto
            {
                Id = employee.Id,
                FullName = employee.FullName,
                Email = employee.Email,
                DepartmentId = employee.DepartmentId,
                DepartmentName = employee.Department != null ? employee.Department.Name : string.Empty,
                JobPositionId = employee.JobPositionId,
                JobPositionTitle = employee.JobPosition != null ? employee.JobPosition.Title : string.Empty
            };
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<EmployeeDto>> PostEmployee(EmployeeCreateDto request)
        {
            var departmentExists = await _context.Departments.AnyAsync(d => d.Id == request.DepartmentId);
            var jobPositionExists = await _context.JobPositions.AnyAsync(j => j.Id == request.JobPositionId);

            if (!departmentExists || !jobPositionExists)
            {
                return BadRequest("DepartmentId or JobPositionId is not valid.");
            }

            var employee = new Employee
            {
                FullName = request.FullName,
                Email = request.Email,
                DepartmentId = request.DepartmentId,
                JobPositionId = request.JobPositionId
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            var created = await GetEmployee(employee.Id);
            return CreatedAtAction(nameof(GetEmployee), new { id = employee.Id }, created.Value);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEmployee(int id, EmployeeCreateDto request)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }

            var departmentExists = await _context.Departments.AnyAsync(d => d.Id == request.DepartmentId);
            var jobPositionExists = await _context.JobPositions.AnyAsync(j => j.Id == request.JobPositionId);

            if (!departmentExists || !jobPositionExists)
            {
                return BadRequest("DepartmentId or JobPositionId is not valid.");
            }

            employee.FullName = request.FullName;
            employee.Email = request.Email;
            employee.DepartmentId = request.DepartmentId;
            employee.JobPositionId = request.JobPositionId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}