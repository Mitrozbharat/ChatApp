namespace ChatApp.Models.Dtos
{
    public class MessageDto
    {
        public int SenderId { get; set; }
        public string SenderName { get; set; }
        public string MessageText { get; set; }
        public DateTime SentAt { get; set; }

        public int ChatId { get; set; }

    }
}
