using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ItemRepository
    {
        private readonly AssignmentDbContext _context;

        public ItemRepository()
        {
            _context = new AssignmentDbContext();
        }

        // 1. Read: Lấy danh sách tất cả sản phẩm
        public List<Item> GetAllItems()
        {
            return _context.Items.ToList();
        }

        // 2. Read: Lấy thông tin một sản phẩm theo ID
        public Item GetItemById(int id)
        {
            return _context.Items.FirstOrDefault(i => i.ItemID == id);
        }

        // 3. Create: Thêm một sản phẩm mới
        public void AddItem(Item item)
        {
            _context.Items.Add(item);
            _context.SaveChanges();
        }

        // 4. Update: Cập nhật thông tin sản phẩm
        public void UpdateItem(Item item)
        {
            // Tìm sản phẩm cũ trong DB
            var existingItem = _context.Items.FirstOrDefault(i => i.ItemID == item.ItemID);

            if (existingItem != null)
            {
                // Gán các giá trị mới
                existingItem.ItemName = item.ItemName;
                existingItem.Size = item.Size;
                existingItem.Price = item.Price;

                // Lưu thay đổi xuống DB
                _context.SaveChanges();
            }
        }

        // 5. Delete: Xóa một sản phẩm theo ID
        public void DeleteItem(int id)
        {
            // Tìm sản phẩm cần xóa
            var item = _context.Items.FirstOrDefault(i => i.ItemID == id);

            if (item != null)
            {
                // Xóa khỏi DB
                _context.Items.Remove(item);
                _context.SaveChanges();
            }
        }
    }
}
