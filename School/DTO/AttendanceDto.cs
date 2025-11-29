namespace School.DTO
{
    public class AttendanceDto
    {
        public int ClassId { get; set; }
        public int StudentId { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; }
        //public int MarkedByTeacherId { get; set; }
        public DateTime CreatedDate { get; set; }

    }
}
