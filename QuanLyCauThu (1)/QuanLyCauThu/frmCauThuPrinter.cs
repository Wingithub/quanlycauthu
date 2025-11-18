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

namespace QuanLyCauThu
{
    public partial class frmCauThuPrinter : Form
    {
        QuanLyCauThuDataContext db = new QuanLyCauThuDataContext();
        public frmCauThuPrinter()
        {
            InitializeComponent();
        }

        private void frmCauThuPrinter_Load(object sender, EventArgs e)
        {
            ReportParameter[] prm = new ReportParameter[1];
            prm[0] = new ReportParameter("NguoiDung", frmDangNhap.name);

            reportViewer1.LocalReport.SetParameters(prm);
            this.reportViewer1.RefreshReport();

           
        }

        

        private void reportViewer1_Load(object sender, EventArgs e)
        {
            var list = db.CAUTHUs
                         .Where(c => c.QuocTich != "Spain")
                         .Select(c => new
                         {
                             c.MaCT,
                             c.TenCauThu,
                             c.ChieuCao_CanNang,
                             c.SoAo,
                             c.ViTri,
                             c.NgaySinh,
                             c.QuocTich
                         })
                         .ToList();

            reportViewer1.LocalReport.DataSources.Clear();
            ReportDataSource rds = new ReportDataSource("DataSetCauThu", list);
            reportViewer1.LocalReport.DataSources.Add(rds);

            reportViewer1.LocalReport.ReportPath = "ReportThongKe.rdlc";
            reportViewer1.RefreshReport();
        }
    }
}
