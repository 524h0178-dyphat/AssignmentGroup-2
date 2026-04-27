using System.ComponentModel.DataAnnotations;

namespace Assignment2_Exer4.Models
{
    public class Agent
    {
        [Key]
        public int AgentID { get; set; }

        [Required]
        public required string AgentName { get; set; } // Thêm required

        public string? Address { get; set; } // Thêm dấu ?

        public virtual ICollection<Order>? Orders { get; set; } // Thêm dấu ?
    }
}