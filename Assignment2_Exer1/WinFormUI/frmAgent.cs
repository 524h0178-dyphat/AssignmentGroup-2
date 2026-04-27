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
    public partial class frmAgent : Form
    {
        private readonly AgentService _agentService;

        public frmAgent()
        {
            InitializeComponent();
            _agentService = new AgentService();
        }

        // 1. Load dữ liệu khi form vừa mở
        private void frmAgent_Load(object sender, EventArgs e)
        {
            LoadAgents();
        }

        private void LoadAgents()
        {
            try
            {
                dgvAgents.DataSource = _agentService.GetAllAgents();
            }
            catch (Exception ex)
            {
                // Show inner exception details to help diagnose EF errors
                string details = ex.Message;
                if (ex.InnerException != null)
                    details += "\nInner: " + ex.InnerException.Message;
                details += "\n\nStackTrace:\n" + ex.ToString();
                MessageBox.Show("Lỗi khi tải dữ liệu: " + details, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 2. Chức năng Thêm Đại lý (Add)
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var agent = new Agent
                {
                    AgentName = txtName.Text,
                    Address = txtAddress.Text
                };

                _agentService.AddAgent(agent);
                MessageBox.Show("Thêm đại lý thành công!");
                LoadAgents(); // Làm mới bảng
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm dữ liệu: " + ex.Message);
            }
        }

        // 3. Chức năng Tìm kiếm theo ID (Get)
        private void btnGet_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtId.Text, out int id))
            {
                var agent = _agentService.GetAgent(id);
                if (agent != null)
                {
                    txtName.Text = agent.AgentName;
                    txtAddress.Text = agent.Address;
                }
                else
                {
                    MessageBox.Show("Không tìm thấy đại lý với ID này!");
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
                    var agent = new Agent
                    {
                        AgentID = id, // Khóa chính để xác định đại lý cần sửa
                        AgentName = txtName.Text,
                        Address = txtAddress.Text
                    };

                    _agentService.UpdateAgent(agent);
                    MessageBox.Show("Cập nhật thành công!");
                    LoadAgents();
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
                var confirm = MessageBox.Show("Bạn có chắc chắn muốn xóa đại lý này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirm == DialogResult.Yes)
                {
                    try
                    {
                        _agentService.DeleteAgent(id);
                        MessageBox.Show("Đã xóa thành công!");
                        LoadAgents();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Không thể xóa. Có thể đại lý này đang có đơn hàng trong hệ thống.\nChi tiết lỗi: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng nhập ID hợp lệ để xóa!");
            }
        }

        // 6. Click vào DataGridView đổ dữ liệu lên TextBox
        private void dgvAgents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAgents.Rows[e.RowIndex];
                txtId.Text = row.Cells["AgentID"].Value?.ToString();
                txtName.Text = row.Cells["AgentName"].Value?.ToString();
                txtAddress.Text = row.Cells["Address"].Value?.ToString();
            }
        }
    }
}
