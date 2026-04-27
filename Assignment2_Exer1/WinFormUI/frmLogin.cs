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
    public partial class frmLogin : Form
    {
        private readonly UserService _userService;

        public frmLogin()
        {
            InitializeComponent();
            _userService = new UserService();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            // Gọi logic kiểm tra đăng nhập
            if (_userService.Login(username, password))
            {
                // Đăng nhập thành công
                frmMain mainForm = new frmMain();

                this.Hide(); // Ẩn form login đi
                mainForm.ShowDialog(); // Mở form Main lên
                this.Close(); // Khi form Main đóng lại thì tắt luôn chương trình
            }
            else
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            // Không gán rỗng hoặc gán sai TextBox ở đây nữa
        }
    }
}
