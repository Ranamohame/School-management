namespace School.DTO
{
    public class AssignmentDto
    {
        public int ClassId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        //public DateTime CreatedDate { get; set; }
        //public int CreatedByTeacherId { get; set; }
    }
}
