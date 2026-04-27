using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment2_Exer4.Models
{
    public class Order
    {
        [Key]
        public int OrderID { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public int AgentID { get; set; }

        [ForeignKey("AgentID")]
        public virtual Agent? Agent { get; set; }

        // Quan hệ 1-Nhiều: Một đơn hàng có nhiều chi tiết sản phẩm
        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}