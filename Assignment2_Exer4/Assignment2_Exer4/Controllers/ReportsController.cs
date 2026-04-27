using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Assignment2_Exer4.Models;
using Assignment2_Exer4.ViewModels;

namespace Assignment2_Exer4.Controllers
{
    public class ReportsController : Controller
    {
        private readonly AssignmentDbContext _context;

        public ReportsController(AssignmentDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index(string filterType, int? agentId)
        {
            // Đổ dữ liệu ra Dropdown chọn Đại lý
            ViewBag.Agents = new SelectList(_context.Agents, "AgentID", "AgentName", agentId);
            ViewBag.CurrentFilter = filterType;

            // 1. Nếu người dùng chọn xem "Top Sản Phẩm"
            if (filterType == "TopItems")
            {
                var topItems = _context.OrderDetails
                    .GroupBy(od => new { od.ItemID, od.Item!.ItemName })
                    .Select(g => new TopItemViewModel
                    {
                        ItemName = g.Key.ItemName,
                        TotalQuantity = g.Sum(x => x.Quantity),
                        TotalRevenue = g.Sum(x => x.Quantity * x.UnitAmount)
                    })
                    .OrderByDescending(x => x.TotalQuantity)
                    .Take(5) // Lấy Top 5
                    .ToList();

                ViewBag.TopItems = topItems;
            }
            // 2. Nếu người dùng chọn xem "Lịch sử mua của Đại lý" và đã chọn 1 Đại lý cụ thể
            else if (filterType == "CustomerHistory" && agentId.HasValue)
            {
                var history = _context.OrderDetails
                    .Include(od => od.Order)
                    .Include(od => od.Item)
                    .Where(od => od.Order!.AgentID == agentId.Value)
                    .OrderByDescending(od => od.Order!.OrderDate)
                    .ToList();

                ViewBag.CustomerHistory = history;
            }

            return View();
        }
    }
}