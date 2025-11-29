using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using School.Data;
using School.Models;
using School.DTO;

namespace School.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]

    public class CoursesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CoursesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetCourses()
        {
            var courses = await _context.Courses.Include(c => c.Department).ToListAsync();
            return Ok(courses);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCourse(int id)
        {
            var course = await _context.Courses.Include(c => c.Department).FirstOrDefaultAsync(x => x.Id == id);
            if (course == null) return NotFound("Course not found");
            return Ok(course);
        }
        [HttpPost]
        public async Task<IActionResult> CreateCourse(CourseDto model)
        {
            if (await _context.Courses.AnyAsync(c => c.Code == model.Code && c.DepartmentId == model.DepartmentId))
                return BadRequest("Course code must be unique per department.");

            var course = new Course
            {
                Name = model.Name,
                Code = model.Code,
                DepartmentId = model.DepartmentId,
                Description = model.Description,
                CreatedDate = DateTime.UtcNow
            };

            await _context.Courses.AddAsync(course);
            await _context.SaveChangesAsync();
            return Ok(course);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCourse(int id, [FromBody] CourseDto model)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound("Course not found");

            course.Name = model.Name;
            course.Description = model.Description;

            await _context.SaveChangesAsync();
            return Ok(course);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound("Course not found");

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            return NoContent();
        }

    }
}
