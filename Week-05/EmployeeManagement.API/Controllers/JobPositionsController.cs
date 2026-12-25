using EmployeeManagement.API.Data;
using EmployeeManagement.API.Models.Domain;
using EmployeeManagement.API.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobPositionsController : ControllerBase
    {
        private readonly EmDbContext _context;

        public JobPositionsController(EmDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<JobPositionDto>>> GetJobPositions()
        {
            return await _context.JobPositions
                .Select(j => new JobPositionDto
                {
                    Id = j.Id,
                    Title = j.Title
                })
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<JobPositionDto>> GetJobPosition(int id)
        {
            var position = await _context.JobPositions.FindAsync(id);
            if (position == null)
            {
                return NotFound();
            }

            return new JobPositionDto
            {
                Id = position.Id,
                Title = position.Title
            };
        }

        [HttpPost]
        public async Task<ActionResult<JobPositionDto>> PostJobPosition(JobPositionCreateDto request)
        {
            var position = new JobPosition
            {
                Title = request.Title
            };

            _context.JobPositions.Add(position);
            await _context.SaveChangesAsync();

            var dto = new JobPositionDto
            {
                Id = position.Id,
                Title = position.Title
            };

            return CreatedAtAction(nameof(GetJobPosition), new { id = position.Id }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutJobPosition(int id, JobPositionCreateDto request)
        {
            var position = await _context.JobPositions.FindAsync(id);
            if (position == null)
            {
                return NotFound();
            }

            position.Title = request.Title;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteJobPosition(int id)
        {
            var position = await _context.JobPositions.FindAsync(id);
            if (position == null)
            {
                return NotFound();
            }

            _context.JobPositions.Remove(position);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}