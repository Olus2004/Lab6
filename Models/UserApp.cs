using System.ComponentModel.DataAnnotations;

namespace Lab6.Models
{
    public class UserApp
    {
        public int Id { get; set; }
        [Required]
        public string? Username { get; set; }
        [Required]
        public string? Password { get; set; }
        [Required]
        public string? Role { get; set; }
    }
}
