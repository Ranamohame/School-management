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
    public class StudentsController : ControllerBase
    {
            private readonly AppDbContext _dbContext;
            public StudentsController(AppDbContext dbContext)
            {
                _dbContext = dbContext;
            }

            [HttpGet("{studentId}/classes")]
            public async Task<IActionResult> ViewClasses(int studentId)
            {
                var enrolledStudentClasses = await _dbContext.StudentClasses
                    .Where(sc => sc.StudentId == studentId)
                    .Include(sc => sc.Class)
                    .ThenInclude(c => c.Course)
                    .Include(sc => sc.Class)
                    .ThenInclude(c => c.Teacher)
                    .ToListAsync();

                if (!enrolledStudentClasses.Any())
                    return NotFound("Student not enrolled in any class");

                var classesOfStudent = enrolledStudentClasses.Select(sc => sc.Class).ToList();
            List<StudentClassDto> classesDto = new List<StudentClassDto>();
            foreach (var studentClass in enrolledStudentClasses) 
            {
                StudentClassDto studentClassDto = new StudentClassDto()
                {
                    ClassName=studentClass.Class.Name,
                    enrollmentDat=studentClass.EnrollmentDate,
                };
                classesDto.Add(studentClassDto);
            }

                var studentEnrolledClasses = new StudentEnrolledClassesDto
                {
                    StudentId = studentId,
                    StudentName = await _dbContext.Users
                        .Where(u => u.Id == studentId)
                        .Select(u => u.Name)
                        .FirstOrDefaultAsync(),
                    classes= classesDto
                };

                return Ok(studentEnrolledClasses);
            }

            [HttpGet("{studentId}/attendance")]
            public async Task<IActionResult> ViewAttendances(int studentId, DateTime from, DateTime to)
            {
                var studentAttendance = await _dbContext.AttendanceRecords
                    .Where(a => a.StudentId == studentId && a.Date >= from && a.Date <= to)
                    .Include(a => a.Student)
                    .ToListAsync();

                var attendanceDtos = studentAttendance.Select(a => new StudentAttendanceDateDto
                {
                    studentId = a.StudentId,
                    studentName = a.Student.Name,
                    date = a.Date,
                    status = a.Status
                }).ToList();

                return Ok(attendanceDtos);
            }

            [HttpGet("{studentId}/assignments")]
            public async Task<IActionResult> ViewAssignments(int studentId)
            {
            var classIds = await _dbContext.StudentClasses
                .Where(sc => sc.StudentId == studentId)
                .Select(sc => sc.ClassId)
                .ToListAsync();

            var assignments = await _dbContext.Assignments
                .Where(a => classIds.Contains(a.ClassId))
                .Include(a => a.Class)
                .ThenInclude(c => c.Teacher)
                .ToListAsync();
 
                return Ok(assignments);
            }

            [HttpPost("submitAssigment")]
            public async Task<IActionResult> SubmitAssignment([FromBody] SubmissionDto submission)
            {
            var userIdClaim = User.FindFirst("UserId") ?? User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized("Invalid token: Student ID not found");

            int studentId = int.Parse(userIdClaim.Value);

            var assignment = await _dbContext.Assignments.FindAsync(submission.AssignmentId);
                if (assignment == null)
                    return NotFound("Assignment not found");

                var existingSubmission = await _dbContext.Submissions
                    .FirstOrDefaultAsync(s => s.AssignmentId == submission.AssignmentId && s.StudentId == studentId);
                if (existingSubmission != null)
                    return BadRequest("Assignment already submitted");
            Submission submissionData = new Submission();
            submissionData.StudentId = studentId;
            submissionData.AssignmentId = submission.AssignmentId;
            submissionData.SubmittedDate = DateTime.Now;
            submissionData.FileUrl = submission.FileUrl;
            submissionData.Grade = 0;
            if (string.IsNullOrEmpty(submission.FileUrl))
                return BadRequest("FileUrl is required for assignment submission.");

            await _dbContext.Submissions.AddAsync(submissionData);
                await _dbContext.SaveChangesAsync();

                return Ok("Assignment submitted successfully");
            }

        [HttpGet("grades")]
        public async Task<IActionResult> ViewGrades()
        {
            var userIdClaim = User.FindFirst("UserId") ?? User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized("Invalid token: Student ID not found");

            int stdId = int.Parse(userIdClaim.Value);

            var submissions = await _dbContext.Submissions
                .Where(s => s.StudentId == stdId)
                .Include(s=>s.Student)
                .Include(s => s.Assignment)
                .ThenInclude(a => a.Class)
                .ToListAsync();
            List<GradesStudentsDTO> GradesStudentsDTOs= new List<GradesStudentsDTO>();
            foreach (var submission in submissions)
            {
                GradesStudentsDTO gradesStudentsDTO = new GradesStudentsDTO()
                {
                    studentId = submission.StudentId,
                    studentName = submission.Student.Name,
                    Grade = submission.Grade,
                    ClassName = submission.Assignment.Class.Name,
                };
                GradesStudentsDTOs.Add(gradesStudentsDTO);


            }
                //var gradeDtos = submissions.Select(s => new GradesStudentsDTO
                //{
                //    studentId = s.StudentId,
                //    studentName = s.Student.Name,
                //    Grade = s.Grade,
                //    ClassName = s.Assignment.Class.Name
                //}).ToList();

                return Ok(GradesStudentsDTOs);
            }

            [HttpGet("notifications")]
            public async Task<IActionResult> GetNotifications()
            {
            var userIdClaim = User.FindFirst("UserId") ?? User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized("Invalid token: Student ID not found");

            int studentId = int.Parse(userIdClaim.Value);
            var notifications = await _dbContext.Notifications
                    .Where(n => n.RecipientRole == "Student" || n.RecipientId == studentId)
                    .ToListAsync();

            foreach (var notification in notifications)
            {
                notification.IsRead= true;
            }

            await _dbContext.SaveChangesAsync();


            return Ok(notifications);
            }



        }
    }
