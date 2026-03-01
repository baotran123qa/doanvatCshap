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
    public partial class Form_baocaomonan : Form
    {
        public Form_baocaomonan()
        {
            InitializeComponent();
            reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer1.ZoomPercent = 100;
            reportViewer1.ZoomMode = ZoomMode.Percent;
        }

        private void Form_baocaomonan_Load(object sender, EventArgs e)
        {

            reportViewer1.LocalReport.ReportEmbeddedResource = "QLCUAHANG.Reportqlmonan.rdlc"; // Tên namespace và tên file RDLC ( địa chỉ dẫn )
            reportViewer1.LocalReport.DataSources.Clear();
            DataTable dt = monandao.ttmonan();
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("Danhsachmonan", dt));
            reportViewer1.RefreshReport();

        }
    }
}
