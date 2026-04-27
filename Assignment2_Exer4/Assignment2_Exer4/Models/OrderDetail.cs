using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment2_Exer4.Models
{
    public class OrderDetail
    {
        [Key]
        public int OrderDetailID { get; set; }

        public int OrderID { get; set; }
        [ForeignKey("OrderID")]
        public virtual Order? Order { get; set; }

        public int ItemID { get; set; }
        [ForeignKey("ItemID")]
        public virtual Item? Item { get; set; }
        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18, 2)")] // Thêm dòng này
        public decimal UnitAmount { get; set; }
    }
}