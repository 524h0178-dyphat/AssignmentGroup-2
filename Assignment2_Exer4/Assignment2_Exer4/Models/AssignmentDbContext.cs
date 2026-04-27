using Microsoft.EntityFrameworkCore;

namespace Assignment2_Exer4.Models
{
    public class AssignmentDbContext : DbContext
    {
        // Constructor để nhận cấu hình chuỗi kết nối từ Program.cs
        public AssignmentDbContext(DbContextOptions<AssignmentDbContext> options)
            : base(options)
        {
        }

        // Định nghĩa các bảng (Tables) trong Database
        public DbSet<Item> Items { get; set; }
        public DbSet<Agent> Agents { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Bạn có thể cấu hình thêm các ràng buộc nâng cao ở đây nếu cần
            base.OnModelCreating(modelBuilder);
        }
    }
}