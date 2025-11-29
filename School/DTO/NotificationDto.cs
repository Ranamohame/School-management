namespace School.DTO
{
    public class NotificationDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string RecipientRole { get; set; }
        public int? RecipientId { get; set; }
    }
}
