using Microsoft.Reporting.WinForms;
using QLCUAHANG.DAO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLCUAHANG
{
    public partial class FormBaocaokhachhang : Form
    {
        public FormBaocaokhachhang()
        {
            InitializeComponent();
            reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer1.ZoomPercent = 100;
            reportViewer1.ZoomMode = ZoomMode.Percent;
        }

        private void FormBaocaokhachhang_Load(object sender, EventArgs e)
        {
            reportViewer1.LocalReport.ReportEmbeddedResource = "QLCUAHANG.Reportqlkhachhang.rdlc"; // Tên namespace và tên file RDLC ( địa chỉ dẫn )
            reportViewer1.LocalReport.DataSources.Clear();
            DataTable dt = Khachhangdao.ttkhachhang();
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("Danhsachkhachhang", dt));
            reportViewer1.RefreshReport();


        }
    }
}
