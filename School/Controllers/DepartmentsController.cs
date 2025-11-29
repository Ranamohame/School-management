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

    public class DepartmentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DepartmentsController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetDepartments()
        {
            var departments = await _context.Departments.ToListAsync();
            return Ok(departments);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDepartment(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null) return NotFound();
            return Ok(department);
        }
        [HttpPost("departments")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateDepartment(DepartmentDto model)
        {
            if (!User.IsInRole("Admin"))
            {
                return Forbid("Only admins are allowed to create departments.");
            }

            if (await _context.Departments.AnyAsync(d => d.Name == model.Name))
            {
                return BadRequest("Department name must be unique.");
            }
            if (model.HeadOfDepartmentId!=0)
            {
                var head = await _context.Users.FindAsync(model.HeadOfDepartmentId);
                if (head != null && head.Role != "Teacher")
                    return BadRequest("Head of Department must be teacher.");
            }


            var department = new Department
            {
                Name = model.Name,
                Description = model.Description,
                HeadOfDepartmentId = model.HeadOfDepartmentId,
                CreatedDate = model.CreatedDate,
                UpdatedDate = model.UpdatedDate

            };

            await _context.Departments.AddAsync(department);
            await _context.SaveChangesAsync();

            return Ok(department);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDepartment(int id, DepartmentDto model)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null) return NotFound();

            if (await _context.Departments.AnyAsync(d => d.Name == model.Name && d.Id != id))
                return BadRequest("Department name must be unique.");

            if (model.HeadOfDepartmentId!=0)
            {
                var head = await _context.Users.FindAsync(model.HeadOfDepartmentId);
                if (head != null && head.Role != "Teacher")
                    return BadRequest("Head of Department must be teacher.");
            }

            department.Name = model.Name;
            department.Description = model.Description;
            department.HeadOfDepartmentId = model.HeadOfDepartmentId;
            department.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(department);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null) return NotFound();

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();

            return Ok("Deleted Successfuly");
        }
    }


}

