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
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
            // Code làm cho form Main mở ra luôn chiếm toàn màn hình
            this.WindowState = FormWindowState.Maximized;
        }

        // --- NHÓM HỆ THỐNG ---
        private void mnuLogout_Click(object sender, EventArgs e)
        {
            // Tắt form Main (sẽ tự động quay lại vòng lặp ở frmLogin để đóng app hoặc bạn có thể code mở lại frmLogin tùy ý)
            this.Close();
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            Application.Exit(); // Thoát hẳn ứng dụng
        }

        // --- NHÓM QUẢN LÝ DANH MỤC ---
        private void mnuManageItems_Click(object sender, EventArgs e)
        {
            frmItem itemForm = new frmItem();
            itemForm.ShowDialog(); // ShowDialog giúp form con nổi lên trên, không bị chìm xuống dưới frmMain
        }

        private void mnuManageAgents_Click(object sender, EventArgs e)
        {
            frmAgent agentForm = new frmAgent();
            agentForm.ShowDialog();
        }

        // --- NHÓM NGHIỆP VỤ ---
        private void mnuCreateOrder_Click(object sender, EventArgs e)
        {
            frmOrder orderForm = new frmOrder();
            orderForm.ShowDialog();
        }

        private void mnuFilter_Click(object sender, EventArgs e)
        {
            frmFilter filterForm = new frmFilter();
            filterForm.ShowDialog();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {

        }
    }
}
