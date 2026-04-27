using BLL;
using DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormUI
{
    public partial class frmItem : Form
    {
        private readonly ItemService _itemService;

        public frmItem()
        {
            InitializeComponent();
            _itemService = new ItemService();
        }

        // 1. Load dữ liệu khi form vừa mở lên
        private void frmItem_Load(object sender, EventArgs e)
        {
            LoadItems();
        }

        private void LoadItems()
        {
            try
            {
                dgvItems.DataSource = _itemService.GetAllItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
            }
        }

        // 2. Chức năng Thêm (Add)
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var item = new Item
                {
                    ItemName = txtName.Text,
                    Size = txtSize.Text,
                    Price = decimal.Parse(txtPrice.Text) // Ép kiểu sang số thập phân
                };

                _itemService.AddItem(item);
                MessageBox.Show("Thêm sản phẩm thành công!");
                LoadItems(); // Làm mới DataGridView
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: Vui lòng kiểm tra lại dữ liệu nhập (Giá phải là số). Chi tiết: " + ex.Message);
            }
        }

        // 3. Chức năng Tìm kiếm theo ID (Get)
        private void btnGet_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtId.Text, out int id))
            {
                var item = _itemService.GetItem(id);
                if (item != null)
                {
                    txtName.Text = item.ItemName;
                    txtSize.Text = item.Size;
                    txtPrice.Text = item.Price.ToString();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy sản phẩm với ID này!");
                }
            }
            else
            {
                MessageBox.Show("Vui lòng nhập ID hợp lệ!");
            }
        }

        // 4. Chức năng Cập nhật (Update)
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (int.TryParse(txtId.Text, out int id))
                {
                    var item = new Item
                    {
                        ItemID = id, // Bắt buộc phải có ID để Entity Framework biết cần update dòng nào
                        ItemName = txtName.Text,
                        Size = txtSize.Text,
                        Price = decimal.Parse(txtPrice.Text)
                    };

                    _itemService.UpdateItem(item);
                    MessageBox.Show("Cập nhật thành công!");
                    LoadItems();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message);
            }
        }

        // 5. Chức năng Xóa (Delete)
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtId.Text, out int id))
            {
                var confirm = MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirm == DialogResult.Yes)
                {
                    _itemService.DeleteItem(id);
                    MessageBox.Show("Đã xóa thành công!");
                    LoadItems();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng nhập ID hợp lệ để xóa!");
            }
        }

        // 6. Tính năng mở rộng: Click vào DataGridView tự động đổ dữ liệu lên TextBox
        private void dgvItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvItems.Rows[e.RowIndex];
                txtId.Text = row.Cells["ItemID"].Value?.ToString();
                txtName.Text = row.Cells["ItemName"].Value?.ToString();
                txtSize.Text = row.Cells["Size"].Value?.ToString();
                txtPrice.Text = row.Cells["Price"].Value?.ToString();
            }
        }
    }
}