using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class OrderService
    {
        private readonly OrderRepository _orderRepository;

        public OrderService()
        {
            _orderRepository = new OrderRepository();
        }

        // Hàm tạo đơn hàng (nhận vào 1 đối tượng Order đã chứa sẵn danh sách OrderDetails)
        public void CreateOrder(Order order)
        {
            // Business Logic: Kiểm tra xem đơn hàng có chi tiết nào không?
            if (order.OrderDetails == null || order.OrderDetails.Count == 0)
            {
                throw new Exception("Đơn hàng phải có ít nhất 1 sản phẩm (OrderDetail).");
            }

            // Gán ngày giờ hiện tại cho đơn hàng nếu chưa có
            if (order.OrderDate == DateTime.MinValue)
            {
                order.OrderDate = DateTime.Now;
            }

            // Đẩy xuống DAL để lưu vào Database
            _orderRepository.AddOrder(order);
        }

        public object GetTopSellingItems()
        {
            return _orderRepository.GetTopSellingItems();
        }

        public object GetPurchaseHistoryByAgent(int agentId)
        {
            return _orderRepository.GetPurchaseHistoryByAgent(agentId);
        }

        public List<OrderReportDTO> GetOrderDetailsForReport(int orderId)
        {
            // Cần gọi _context bên DAL, bạn viết hàm này bên OrderRepository rồi BLL gọi lên nhé
            return _orderRepository.GetOrderDetailsForReport(orderId);
        }
    }
}
