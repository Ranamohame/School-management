using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace School.Models
{
    public class Class
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int CourseId { get; set; }
        public int TeacherId { get; set; }
        public int Semester {  get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        [ForeignKey("TeacherId")]

        public User Teacher { get; set; }
        [ForeignKey("CourseId")]
        [JsonIgnore]
        public Course Course { get; set; }



    }
}
