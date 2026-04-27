using BLL;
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
    public partial class frmFilter : Form
    {
        private readonly OrderService _orderService;
        private readonly AgentService _agentService;

        public frmFilter()
        {
            InitializeComponent();
            _orderService = new OrderService();
            _agentService = new AgentService();
        }

        private void frmFilter_Load(object sender, EventArgs e)
        {
            // Nạp các tùy chọn lọc
            cmbFilterType.Items.Add("Top Sản phẩm bán chạy nhất");
            cmbFilterType.Items.Add("Lịch sử mua hàng của Đại lý");
            cmbFilterType.SelectedIndex = 0;

            // Nạp danh sách Đại lý vào cmbAgent (ẩn đi lúc đầu)
            cmbAgent.DataSource = _agentService.GetAllAgents();
            cmbAgent.DisplayMember = "AgentName";
            cmbAgent.ValueMember = "AgentID";
            cmbAgent.Visible = false;
        }

        private void cmbFilterType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Nếu chọn "Lịch sử mua...", hiện ComboBox chọn Đại lý lên
            cmbAgent.Visible = (cmbFilterType.SelectedIndex == 1);
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            if (cmbFilterType.SelectedIndex == 0) // Top sản phẩm
            {
                try
                {
                    dgvResult.DataSource = _orderService.GetTopSellingItems();
                }
                catch (Exception ex)
                {
                    string details = ex.Message;
                    if (ex.InnerException != null)
                        details += "\nInner: " + ex.InnerException.Message;
                    details += "\n\nStackTrace:\n" + ex.ToString();
                    MessageBox.Show("Lỗi khi tải dữ liệu: " + details, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (cmbFilterType.SelectedIndex == 1) // Lịch sử đại lý
            {
                try
                {
                    int agentId = (int)cmbAgent.SelectedValue;
                    dgvResult.DataSource = _orderService.GetPurchaseHistoryByAgent(agentId);
                }
                catch (Exception ex)
                {
                    string details = ex.Message;
                    if (ex.InnerException != null)
                        details += "\nInner: " + ex.InnerException.Message;
                    details += "\n\nStackTrace:\n" + ex.ToString();
                    MessageBox.Show("Lỗi khi tải dữ liệu: " + details, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
