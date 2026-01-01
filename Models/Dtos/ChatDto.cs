namespace ChatApp.Models.Dtos
{
    public class ChatDto
    {
        public int ChatId { get; set; }
        public string ChatName { get; set; }
        public bool IsGroup { get; set; }
        public List<string> Members { get; set; }
     
    }
}
