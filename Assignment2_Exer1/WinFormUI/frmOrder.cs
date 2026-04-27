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
    public partial class frmOrder : Form
    {
        private readonly AgentService _agentService;
        private readonly ItemService _itemService;
        private readonly OrderService _orderService;

        // Tạo một DataTable để làm Giỏ hàng tạm thời
        private DataTable _cartTable;

        public frmOrder()
        {
            InitializeComponent();
            _agentService = new AgentService();
            _itemService = new ItemService();
            _orderService = new OrderService();

            InitCartTable();
        }

        // 1. Khởi tạo cấu trúc Giỏ hàng
        private void InitCartTable()
        {
            _cartTable = new DataTable();
            _cartTable.Columns.Add("ItemID", typeof(int));
            _cartTable.Columns.Add("ItemName", typeof(string));
            _cartTable.Columns.Add("Quantity", typeof(int));
            _cartTable.Columns.Add("Price", typeof(decimal));
            _cartTable.Columns.Add("SubTotal", typeof(decimal)); // Thành tiền = SL * Giá

            dgvCart.DataSource = _cartTable;
        }

        // 2. Load dữ liệu Đại lý và Sản phẩm khi mở form
        private void frmOrder_Load(object sender, EventArgs e)
        {
            try
            {
                // Đổ dữ liệu vào ComboBox Đại lý
                cmbAgent.DataSource = _agentService.GetAllAgents();
                cmbAgent.DisplayMember = "AgentName"; // Cột hiển thị
                cmbAgent.ValueMember = "AgentID";     // Cột lấy giá trị (ID)

                // Đổ dữ liệu vào ComboBox Sản phẩm
                cmbItem.DataSource = _itemService.GetAllItems();
                cmbItem.DisplayMember = "ItemName";
                cmbItem.ValueMember = "ItemID";
            }
            catch (Exception ex)
            {
                string details = ex.Message;
                if (ex.InnerException != null)
                    details += "\nInner: " + ex.InnerException.Message;
                details += "\n\nStackTrace:\n" + ex.ToString();
                MessageBox.Show("Lỗi tải dữ liệu: " + details, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 3. Tự động cập nhật giá tiền khi chọn Sản phẩm khác
        private void cmbItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbItem.SelectedItem is Item selectedItem)
            {
                txtPrice.Text = selectedItem.Price.ToString("N2"); // N2 là định dạng số thập phân
            }
        }

        // 4. Chức năng Thêm sản phẩm vào giỏ
        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (cmbItem.SelectedItem is Item selectedItem)
            {
                int quantity = (int)nudQuantity.Value;
                decimal price = selectedItem.Price;
                decimal subTotal = quantity * price;

                // Thêm dòng mới vào DataTable (Giỏ hàng)
                _cartTable.Rows.Add(selectedItem.ItemID, selectedItem.ItemName, quantity, price, subTotal);

                UpdateTotalAmount(); // Tính lại tổng tiền
            }
        }

        // 5. Cập nhật Tổng tiền hiển thị trên Label
        private void UpdateTotalAmount()
        {
            decimal total = 0;
            foreach (DataRow row in _cartTable.Rows)
            {
                total += Convert.ToDecimal(row["SubTotal"]);
            }
            lblTotal.Text = $"Tổng tiền: {total:N2} VNĐ";
        }

        // 6. Xử lý LƯU ĐƠN HÀNG (Đã tích hợp hỏi In Báo cáo)
        private void btnSaveOrder_Click(object sender, EventArgs e)
        {
            if (_cartTable.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống. Vui lòng thêm sản phẩm!");
                return;
            }

            try
            {
                // Khởi tạo đối tượng Order (Bảng cha)
                Order newOrder = new Order
                {
                    AgentID = (int)cmbAgent.SelectedValue,
                    OrderDate = dtpOrderDate.Value
                };

                // Đọc dữ liệu từ Giỏ hàng đưa vào danh sách OrderDetails (Bảng con)
                foreach (DataRow row in _cartTable.Rows)
                {
                    OrderDetail detail = new OrderDetail
                    {
                        ItemID = Convert.ToInt32(row["ItemID"]),
                        Quantity = Convert.ToInt32(row["Quantity"]),
                        UnitAmount = Convert.ToDecimal(row["Price"])
                    };

                    newOrder.OrderDetails.Add(detail);
                }

                // Gửi toàn bộ cục dữ liệu xuống BLL để lưu vào DB
                _orderService.CreateOrder(newOrder);

                // ==========================================
                // TÍCH HỢP REPORT: Hỏi người dùng có muốn in hóa đơn không
                // ==========================================
                DialogResult printConfirm = MessageBox.Show(
                    "Lưu đơn hàng thành công! Bạn có muốn xem và in hóa đơn không?",
                    "In Hóa Đơn",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (printConfirm == DialogResult.Yes)
                {
                    // Nhờ Entity Framework, newOrder.OrderID đã được tự động sinh ra sau khi Save
                    frmReport reportForm = new frmReport(newOrder.OrderID);
                    reportForm.ShowDialog();
                }

                // Reset giỏ hàng sau khi lưu xong (dù có in hay không)
                _cartTable.Rows.Clear();
                UpdateTotalAmount();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
