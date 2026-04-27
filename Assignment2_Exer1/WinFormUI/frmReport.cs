using BLL;
using DAL;
using Microsoft.Reporting.WinForms;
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
    public partial class frmReport : Form
    {
        private readonly int _orderId;
        private readonly OrderService _orderService;

        // Khởi tạo form với mã đơn hàng cụ thể
        public frmReport(int orderId)
        {
            InitializeComponent();
            _orderId = orderId;
            _orderService = new OrderService();
        }



        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }

        private void frmReport_Load(object sender, EventArgs e)
        {
            try
            {
                List<OrderReportDTO> data = _orderService.GetOrderDetailsForReport(_orderId);

                // 2. Cấu hình ReportViewer
                reportViewer1.LocalReport.ReportPath = "rptOrder.rdlc"; // Đường dẫn file thiết kế
                reportViewer1.LocalReport.DataSources.Clear();

                // 3. Đổ dữ liệu vào đúng Dataset đã đặt tên trong file .rdlc
                ReportDataSource rds = new ReportDataSource("DataSet1", data);
                reportViewer1.LocalReport.DataSources.Add(rds);

                // 4. Làm mới và hiển thị
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị báo cáo: " + ex.Message);
            }
        }
    }
}
