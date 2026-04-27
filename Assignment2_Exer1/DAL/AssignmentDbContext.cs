using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class AssignmentDbContext : DbContext
    {
        // Tên "SE_Assignment2DB" phải khớp với connection string trong App.config của UI
        public AssignmentDbContext() : base("name=SE_Assignment2DB")
        {
            // Thiết lập Initializer để tự động tạo và seed dữ liệu
            System.Data.Entity.Database.SetInitializer<AssignmentDbContext>(new AssignmentDbInitializer());
        }

        public DbSet<Users> Users { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Agent> Agents { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
    }
}