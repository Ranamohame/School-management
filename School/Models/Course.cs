using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace School.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Code { get; set; }
        public string Description { get; set; }
        public int DepartmentId { get; set; }
        public float Credits { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        [JsonIgnore]
        [ForeignKey("DepartmentId")]
        public Department Department { get; set; }
        [JsonIgnore]

        public List<Class> Classes { get; set; }
    }
}
