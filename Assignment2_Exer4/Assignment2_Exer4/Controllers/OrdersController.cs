using Assignment2_Exer4.Models;
using Assignment2_Exer4.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Assignment2_Exer4.Controllers
{
    public class OrdersController : Controller
    {
        private readonly AssignmentDbContext _context;

        public OrdersController(AssignmentDbContext context)
        {
            _context = context;
        }

        // 1. Mở màn hình Tạo Đơn Hàng
        [HttpGet]
        public IActionResult Create()
        {
            // Lấy danh sách Đại lý và Sản phẩm đổ ra View để làm Dropdown (Combobox)
            ViewBag.Agents = new SelectList(_context.Agents, "AgentID", "AgentName");
            ViewBag.Items = new SelectList(_context.Items, "ItemID", "ItemName");
            return View();
        }

        // 2. API Nhận dữ liệu Giỏ hàng từ giao diện (Javascript) gửi lên
        [HttpPost]
        public IActionResult SaveOrder([FromBody] OrderSubmitViewModel model)
        {
            if (model.Details == null || !model.Details.Any())
            {
                return BadRequest("Đơn hàng phải có ít nhất 1 sản phẩm!");
            }

            try
            {
                // Bước A: Tạo Đơn hàng cha
                var newOrder = new Order
                {
                    AgentID = model.AgentID,
                    OrderDate = model.OrderDate,
                    OrderDetails = new List<OrderDetail>()
                };

                // Bước B: Lặp qua giỏ hàng để tạo Chi tiết đơn
                foreach (var detail in model.Details)
                {
                    // Truy vấn Item để lấy giá thực tế (Tránh bị hack giá từ Frontend)
                    var itemInfo = _context.Items.FirstOrDefault(i => i.ItemID == detail.ItemID);
                    if (itemInfo != null)
                    {
                        newOrder.OrderDetails.Add(new OrderDetail
                        {
                            ItemID = detail.ItemID,
                            Quantity = detail.Quantity,
                            UnitAmount = itemInfo.Price
                        });
                    }
                }

                // Bước C: Lưu toàn bộ vào Database
                _context.Orders.Add(newOrder);
                _context.SaveChanges();

                // Trả về ID của đơn hàng vừa tạo để lát nữa làm chức năng In (Print)
                return Json(new { success = true, orderId = newOrder.OrderID });
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi khi lưu đơn hàng: " + ex.Message);
            }
        }

        // 3. Hiển thị trang In Hóa Đơn
        [HttpGet]
        public IActionResult PrintOrder(int id)
        {
            // Tìm đơn hàng theo ID, kết nối (JOIN) với bảng Agent và bảng Item để lấy tên
            var order = _context.Orders
                .Include(o => o.Agent)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Item)
                .FirstOrDefault(o => o.OrderID == id);

            if (order == null)
            {
                return NotFound("Không tìm thấy đơn hàng!");
            }

            return View(order);
        }
    }
}