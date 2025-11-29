using System.ComponentModel.DataAnnotations.Schema;

namespace School.Models
{
    public class StudentClass
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int ClassId { get; set; }
        public DateTime EnrollmentDate { get; set; }
        [ForeignKey("StudentId")]
        public User Student { get; set; }
        [ForeignKey("ClassId")]
        public Class Class { get; set; }
    }
}
