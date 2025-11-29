using System.ComponentModel.DataAnnotations.Schema;

namespace School.Models
{
    public class Submission
    {
        public int Id { get; set; }
        public int AssignmentId { get; set; }
        public int StudentId { get; set; }
        public DateTime SubmittedDate { get; set; }
        public string FileUrl { get; set; }
        public float? Grade { get; set; }
        public int? GradedByTeacherId { get; set; }
        public string? Remark { get; set; }
        //[ForeignKey("GradedByTeacherId")]
        //public User? Teacher { get; set; }
        [ForeignKey("StudentId")]
        public User Student { get; set; }
        [ForeignKey("AssignmentId")]
        public Assignment Assignment { get; set; }  
    }
}
