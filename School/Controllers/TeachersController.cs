using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using School.Data;
using School.DTO;
using School.Models;
using System.Security.Claims;

namespace School.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Teacher")]

    public class TeachersController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;
        public TeachersController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        [HttpPost("createClass")]
        public async Task<IActionResult> createClasses(ClassDto classe)
        {
           
            Class classs= new Class();
            classs.Name = classe.Name;
            classs.CourseId = classe.CourseId;
            classs.TeacherId = classe.TeacherId;
            classs.Semester = classe.Semester;
            classs.StartDate = classe.StartDate;
            classs.EndDate = classe.EndDate;
            classs.IsActive = classe.IsActive;
            classs.CreatedDate = DateTime.Now;
            classs.UpdatedDate = DateTime.Now;
            _appDbContext.Classes.Add(classs);
            await _appDbContext.SaveChangesAsync();
            return Ok("Added");

        }
        [HttpPut("UpdateClass/{id}")]
        public async Task<IActionResult> UpdateClass(int id, ClassDto updatedClass)
        {
            var classRoom = await _appDbContext.Classes.FindAsync(id);
            if (classRoom == null) return NotFound();

            classRoom.Name = updatedClass.Name;
            classRoom.CourseId = updatedClass.CourseId;
            classRoom.IsActive = updatedClass.IsActive;

            await _appDbContext.SaveChangesAsync();
            return Ok("Updated");
        }
        [HttpPut("{classId}/deactivate")]
        public async Task<IActionResult> deactivaeClasses(int classId)
        {
            var classRoom = await _appDbContext.Classes.FindAsync(classId);
            if (classRoom == null) return NotFound();

            classRoom.IsActive = 0;
            await _appDbContext.SaveChangesAsync();

            return Ok(new { message = "Class deactivated successfully" });
        }

        [Authorize(Roles = "Teacher")]
        [HttpPost("classes{classId}/assignStudent{studentId}")]
        public async Task<IActionResult> AssignStudent(int classId, int studentId)
        {
            var cls = await _appDbContext.Classes.FindAsync(classId);
            var student = await _appDbContext.Users.FindAsync(studentId);

            if (cls == null)
                return NotFound("Class not found");
            if (student == null)
                return NotFound("Student not found");
            if (student.Role != "Student")
                return BadRequest("Only students can be assigned to classes");

            var exists = await _appDbContext.StudentClasses
                .AnyAsync(sc => sc.ClassId == classId && sc.StudentId == studentId);

            if (exists)
                return BadRequest("Student is already enrolled in this class");

            _appDbContext.StudentClasses.Add(new StudentClass
            {
                ClassId = classId,
                StudentId = studentId
            });

            await _appDbContext.SaveChangesAsync();
            return Ok("Student assigned to class");
        }
        [HttpPost("attendance")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> MarkAttendance(AttendanceDto model)
        {

            var userIdClaim = User.FindFirst("UserId") ?? User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized("Invalid token: Teacher ID not found");
            int teacherId = int.Parse(userIdClaim.Value);



            var classObj = await _appDbContext.Classes.FindAsync(model.ClassId);

            if (classObj == null)
                return NotFound("Class not found.");

            if (classObj.TeacherId != teacherId)
                return Forbid("Only the assigned teacher can mark attendance.");

            model.CreatedDate = DateTime.Now;

            Attendance Att = new Attendance()
            {
                ClassId = model.ClassId,
                StudentId = model.StudentId,
                Status = model.Status,
                MarkedByTeacherId =teacherId,
                CreatedDate = DateTime.Now,
                Date=DateTime.Now,
            };

            _appDbContext.AttendanceRecords.Add(Att);
            await _appDbContext.SaveChangesAsync();
            return Ok("Attendance marked successfully.");
        }

        [HttpGet("attendance/{classId}")]
        public async Task<IActionResult> GetAttendance(int classId)
        {
            var attendance = await _appDbContext.AttendanceRecords
                .Where(a => a.ClassId == classId)
                .ToListAsync();

            return Ok(attendance);
        }
        [HttpPost("assignments")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> CreateAssignment(AssignmentDto model)
        {
            if (model.DueDate <= DateTime.Now)
                return BadRequest("Due date cannot be in the past.");

            var teacherId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var classObj = await _appDbContext.Classes.FindAsync(model.ClassId);

            if (classObj == null)
                return NotFound("Class not found.");

            if (classObj.TeacherId != teacherId)
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "Only the assigned teacher can create assignments for this class." });

            Assignment assignment = new Assignment()
            {
                ClassId = model.ClassId,
                Title = model.Title,
                Description = model.Description,
                DueDate = model.DueDate,
                CreatedDate = DateTime.Now,
                CreatedByTeacherId = teacherId
            };

            _appDbContext.Assignments.Add(assignment);
            await _appDbContext.SaveChangesAsync();
            return Ok("Assignment created successfully.");
        }

        [HttpGet("assignments/{classId}")]
        public async Task<IActionResult> GetAssignments(int classId)
        {
            var assignments = await _appDbContext.Assignments
                .Where(a => a.ClassId == classId)
                .ToListAsync();

            return Ok(assignments);
        }

        [HttpPost("assignments/{id}/grade")]
        public async Task<IActionResult> GradeAssignment(int id, [FromBody] float grade)
        {
            var submission = await _appDbContext.Submissions.FindAsync(id);
            if (submission == null) return NotFound();

            submission.Grade = grade;
            await _appDbContext.SaveChangesAsync();
            return Ok("Assignment graded");
        }

        [HttpPost("notifications")]
        public async Task<IActionResult> SendNotification(NotificationDto model)
        {
            Notification notification = new Notification()
            {
                Message = model.Message,
                RecipientId = model.RecipientId,
                RecipientRole = model.RecipientRole,
                CreatedDate = DateTime.Now,
                Title = model.Title,
                IsRead = false

            };


            _appDbContext.Notifications.Add(notification);
            await _appDbContext.SaveChangesAsync();
            return Ok("Notification sent");
        }

    }
}
