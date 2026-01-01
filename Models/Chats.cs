using System.ComponentModel.DataAnnotations;

namespace ChatApp.Models
{
    public class Chats
    {
        [Key]
        public int ChatId { get; set; }

        [MaxLength(100)]
        public string ChatName { get; set; } // For group chats

        public bool IsGroup { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<ChatMember> ChatMembers { get; set; }
        public ICollection<Message> Messages { get; set; }
    }
}
