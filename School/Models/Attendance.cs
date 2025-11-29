using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace School.Models
{
    public class Attendance
    {
        public int Id { get; set; }
        public int ClassId { get; set; }
        public int StudentId { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; }
        public int MarkedByTeacherId { get; set; }
        public DateTime CreatedDate { get; set; }
        [JsonIgnore]
        [ForeignKey("ClassId")]
        public Class Class { get; set; }
        [JsonIgnore]

        [ForeignKey("StudentId")]
        public User Student { get; set; }
        [JsonIgnore]

        [ForeignKey("MarkedByTeacherId")]
        public User Teacher { get; set; }
    }
}
