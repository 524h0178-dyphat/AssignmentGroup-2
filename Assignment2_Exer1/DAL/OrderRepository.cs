using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class OrderRepository
    {
        private readonly AssignmentDbContext _context;

        public OrderRepository()
        {
            _context = new AssignmentDbContext();
        }

        // Nhờ cấu trúc ICollection trong class Order, khi bạn truyền vào 1 Order chứa sẵn
        // danh sách OrderDetails, Entity Framework sẽ tự động Insert cả bảng Order và bảng OrderDetail
        // trong cùng một Transaction. Nếu lỗi, nó tự Rollback.
        public void AddOrder(Order order)
        {
            _context.Orders.Add(order);
            _context.SaveChanges();
        }

        // Lấy Top 5 sản phẩm bán chạy nhất
        public object GetTopSellingItems()
        {
            return _context.OrderDetails
                .GroupBy(od => new { od.ItemID, od.Item.ItemName })
                .Select(g => new {
                    Mã_SP = g.Key.ItemID,
                    Tên_Sản_Phẩm = g.Key.ItemName,
                    Tổng_Số_Lượng_Đã_Bán = g.Sum(x => x.Quantity)
                })
                .OrderByDescending(x => x.Tổng_Số_Lượng_Đã_Bán)
                .Take(5)
                .ToList();
        }

        // Xem lịch sử mua hàng của 1 Đại lý cụ thể
        public object GetPurchaseHistoryByAgent(int agentId)
        {
            return _context.OrderDetails
                .Where(od => od.Order.AgentID == agentId)
                .Select(od => new {
                    Mã_Đơn = od.OrderID,
                    Ngày_Mua = od.Order.OrderDate,
                    Tên_Sản_Phẩm = od.Item.ItemName,
                    Số_Lượng = od.Quantity,
                    Thành_Tiền = od.Quantity * od.UnitAmount
                })
                .OrderByDescending(x => x.Ngày_Mua)
                .ToList();
        }

        public List<OrderReportDTO> GetOrderDetailsForReport(int orderId)
        {
            return _context.OrderDetails
                .Where(od => od.OrderID == orderId)
                .Select(od => new OrderReportDTO
                {
                    OrderID = od.OrderID,
                    OrderDate = od.Order.OrderDate,
                    AgentName = od.Order.Agent.AgentName, // Lấy tên đại lý qua bảng Order
                    ItemName = od.Item.ItemName,          // Lấy tên SP qua bảng Item
                    Quantity = od.Quantity,
                    UnitAmount = od.UnitAmount,
                    SubTotal = od.Quantity * od.UnitAmount
                })
                .ToList();
        }
    }
}