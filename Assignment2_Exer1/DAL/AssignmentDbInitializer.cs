using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace DAL
{
    public class AssignmentDbInitializer : DropCreateDatabaseAlways<AssignmentDbContext>
    {
        protected override void Seed(AssignmentDbContext context)
        {
            // 1. Thêm Users
            context.Users.AddRange(new List<Users>
            {
                new Users { UserName = "admin", Password = "admin123", Email = "admin@tdtu.edu.vn", IsLocked = false },
                new Users { UserName = "phatpham", Password = "phat123", Email = "phat@gmail.com", IsLocked = false },
                new Users { UserName = "vinhhung", Password = "hung123", Email = "hung@gmail.com", IsLocked = false },
                new Users { UserName = "hoaan", Password = "an123", Email = "an@gmail.com", IsLocked = false }
            });

            // 2. Thêm Items
            var items = new List<Item>
            {
                new Item { ItemName = "Laptop Dell XPS 15", Size = "15 inch", Price = 1500.00m },
                new Item { ItemName = "MacBook Pro M3", Size = "14 inch", Price = 2000.00m },
                new Item { ItemName = "Bàn phím cơ Keychron K8", Size = "TKL", Price = 80.00m },
                new Item { ItemName = "Chuột Logitech MX Master 3", Size = "Standard", Price = 99.00m },
                new Item { ItemName = "Màn hình LG UltraGear", Size = "27 inch", Price = 350.00m },
                new Item { ItemName = "RAM Corsair Vengeance 16GB", Size = "DDR5", Price = 75.00m },
                new Item { ItemName = "Ổ cứng SSD Samsung 980", Size = "1TB", Price = 120.00m },
                new Item { ItemName = "Card đồ họa RTX 4060", Size = "Standard", Price = 400.00m },
                new Item { ItemName = "Tai nghe Sony WH-1000XM5", Size = "Over-ear", Price = 350.00m },
                new Item { ItemName = "Micro thu âm Rode NT1", Size = "Standard", Price = 200.00m },
                new Item { ItemName = "Webcam Logitech C920", Size = "1080p", Price = 70.00m },
                new Item { ItemName = "Đế tản nhiệt Cooler Master", Size = "15-17 inch", Price = 30.00m },
                new Item { ItemName = "Cáp HDMI Ugreen 2m", Size = "2m", Price = 10.00m },
                new Item { ItemName = "Balo chống sốc Tomtoc", Size = "15 inch", Price = 50.00m },
                new Item { ItemName = "USB Kingston DataTraveler", Size = "64GB", Price = 15.00m }
            };
            context.Items.AddRange(items);

            // 3. Thêm Agents
            var agents = new List<Agent>
            {
                new Agent { AgentName = "Đại lý Vĩnh Hưng", Address = "Quận 7, TP.HCM" },
                new Agent { AgentName = "Đại lý Hòa An", Address = "Quận 4, TP.HCM" },
                new Agent { AgentName = "GearVN Cống Quỳnh", Address = "Quận 1, TP.HCM" },
                new Agent { AgentName = "Phong Vũ Nguyễn Thị Minh Khai", Address = "Quận 3, TP.HCM" },
                new Agent { AgentName = "Hacom Chi nhánh Nam", Address = "Quận 10, TP.HCM" },
                new Agent { AgentName = "MemoryZone", Address = "Quận 5, TP.HCM" },
                new Agent { AgentName = "An Phát PC", Address = "Quận Tân Bình, TP.HCM" },
                new Agent { AgentName = "Tin học Ngôi Sao", Address = "Quận Bình Thạnh, TP.HCM" },
                new Agent { AgentName = "Laptop Vàng", Address = "Quận Phú Nhuận, TP.HCM" },
                new Agent { AgentName = "CellphoneS Nguyễn Thái Học", Address = "Quận 1, TP.HCM" },
                new Agent { AgentName = "FPT Shop Huỳnh Tấn Phát", Address = "Quận 7, TP.HCM" },
                new Agent { AgentName = "Thế Giới Di Động", Address = "Quận 8, TP.HCM" },
                new Agent { AgentName = "Hoàng Hà Mobile", Address = "Quận Gò Vấp, TP.HCM" },
                new Agent { AgentName = "Bạch Long Mobile", Address = "Quận 11, TP.HCM" },
                new Agent { AgentName = "ShopIT Thủ Đức", Address = "TP. Thủ Đức" }
            };
            context.Agents.AddRange(agents);
            context.SaveChanges(); // Lấy ID cho Items và Agents

            // 4. Thêm Orders mẫu
            var orders = new List<Order>
            {
                new Order { OrderDate = new DateTime(2026, 4, 20, 8, 30, 0), AgentID = agents[0].AgentID }, // 1
                new Order { OrderDate = new DateTime(2026, 4, 21, 10, 15, 0), AgentID = agents[1].AgentID }, // 2
                new Order { OrderDate = new DateTime(2026, 4, 22, 14, 20, 0), AgentID = agents[2].AgentID }, // 3
                new Order { OrderDate = new DateTime(2026, 4, 23, 9, 0, 0), AgentID = agents[0].AgentID }, // 4
                new Order { OrderDate = new DateTime(2026, 4, 23, 11, 45, 0), AgentID = agents[3].AgentID }  // 5
            };
            
            // Order 1
            orders[0].OrderDetails.Add(new OrderDetail { ItemID = items[0].ItemID, Quantity = 2, UnitAmount = 1500.00m });
            orders[0].OrderDetails.Add(new OrderDetail { ItemID = items[2].ItemID, Quantity = 5, UnitAmount = 80.00m });
            
            // Order 2
            orders[1].OrderDetails.Add(new OrderDetail { ItemID = items[1].ItemID, Quantity = 1, UnitAmount = 2000.00m });
            orders[1].OrderDetails.Add(new OrderDetail { ItemID = items[3].ItemID, Quantity = 2, UnitAmount = 99.00m });
            
            // Order 3
            orders[2].OrderDetails.Add(new OrderDetail { ItemID = items[4].ItemID, Quantity = 10, UnitAmount = 350.00m });
            
            // Order 4
            orders[3].OrderDetails.Add(new OrderDetail { ItemID = items[7].ItemID, Quantity = 3, UnitAmount = 400.00m });
            orders[3].OrderDetails.Add(new OrderDetail { ItemID = items[5].ItemID, Quantity = 6, UnitAmount = 75.00m });
            
            // Order 5
            orders[4].OrderDetails.Add(new OrderDetail { ItemID = items[14].ItemID, Quantity = 20, UnitAmount = 15.00m });

            context.Orders.AddRange(orders);
            context.SaveChanges();
            
            base.Seed(context);
        }
    }
}
