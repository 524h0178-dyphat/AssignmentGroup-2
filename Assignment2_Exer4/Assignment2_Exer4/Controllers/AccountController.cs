using Assignment2_Exer4.Models;
using Microsoft.AspNetCore.Mvc;

namespace Assignment2_Exer4.Controllers
{
    public class AccountController : Controller
    {
        private readonly AssignmentDbContext _context;

        public AccountController(AssignmentDbContext context)
        {
            _context = context;
        }

        // 1. Hiển thị form đăng nhập
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // 2. Xử lý khi bấm nút Đăng nhập
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            // Kiểm tra trong database xem có user này không
            var user = _context.Users.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user != null)
            {
                // Nếu đúng, chuyển hướng về trang chủ (Main Form)
                return RedirectToAction("Index", "Home");
            }

            // Nếu sai, báo lỗi
            ViewBag.Error = "Sai tài khoản hoặc mật khẩu!";
            return View();
        }
    }
}