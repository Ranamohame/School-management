using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace School.Models
{
    public class Assignment
    {
        public int Id { get; set; }
        public int ClassId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedByTeacherId { get; set; }
        [ForeignKey("ClassId")]
        [JsonIgnore]
        public Class Class { get; set; }
        [ForeignKey("CreatedByTeacherId")]
        [JsonIgnore]

        public User Teacher { get; set; }
    }
}
