namespace School.DTO
{
    public class SubmissionDto
    {
        public int Id { get; set; }
        public int AssignmentId { get; set; }
        //public int StudentId { get; set; }
        public DateTime SubmittedDate { get; set; }
        public string FileUrl { get; set; }
    }
}
