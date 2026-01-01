using System.ComponentModel.DataAnnotations;

namespace ChatApp.Models.Dtos
{
    public class UserDto
    {
        [Required, MaxLength(50)]
        public string Username { get; set; }

        [Required, MaxLength(100)]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; } // Store hashed password

    }
}
