using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChatApp.Models
{
    public class ChatMember
    {
        [Key]
        public int ChatMemberId { get; set; }

        [ForeignKey("Chat")]
        public int ChatId { get; set; }
        public Chats Chat { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }
        public Users User { get; set; }

        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    }
}
