using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class ItemService
    {
        private readonly ItemRepository _itemRepository;

        public ItemService()
        {
            _itemRepository = new ItemRepository();
        }

        public List<Item> GetAllItems()
        {
            return _itemRepository.GetAllItems();
        }

        public Item GetItem(int id)
        {
            return _itemRepository.GetItemById(id);
        }

        public void AddItem(Item item)
        {
            // Ví dụ Business Logic: Không cho phép thêm Item có giá âm
            if (item.Price < 0)
            {
                throw new System.Exception("Giá sản phẩm không được nhỏ hơn 0");
            }
            _itemRepository.AddItem(item);
        }

        public void UpdateItem(Item item)
        {
            if (item.Price < 0)
            {
                throw new System.Exception("Giá sản phẩm không được nhỏ hơn 0");
            }
            _itemRepository.UpdateItem(item);
        }

        public void DeleteItem(int id)
        {
            _itemRepository.DeleteItem(id);
        }
    }
}
