using School.Models;

namespace School.DTO
{
    public class StudentEnrolledClassesDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }

        public List<StudentClassDto> classes { get; set; }
    }
}
