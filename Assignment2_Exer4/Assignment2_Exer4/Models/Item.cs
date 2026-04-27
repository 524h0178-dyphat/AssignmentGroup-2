using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment2_Exer4.Models
{
    public class Item
    {
        [Key]
        public int ItemID { get; set; }

        [Required]
        [StringLength(100)]
        public required string ItemName { get; set; } // Thêm chữ required

        public string? Size { get; set; } // Thêm dấu ?

        [Range(0, double.MaxValue)]
        [Column(TypeName = "decimal(18, 2)")] // Thêm dòng này
        public decimal Price { get; set; }

        // Thêm dấu ? cho object liên kết
        public virtual ICollection<OrderDetail>? OrderDetails { get; set; }
    }
}