using System.ComponentModel.DataAnnotations;

namespace Assignment2_Exer4.Models
{
    public class User
    {
        [Key]
        public int UserID { get; set; }

        [Required]
        public required string Username { get; set; } // Thêm chữ required

        [Required]
        public required string Password { get; set; } // Thêm chữ required

        public string? Email { get; set; } // Thêm dấu ? (cho phép null)
    }
}