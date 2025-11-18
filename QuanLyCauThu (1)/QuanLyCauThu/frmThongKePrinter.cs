using Microsoft.Reporting.WinForms;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCauThu
{
    public partial class frmThongKePrinter : Form
    {
        private int _maCT;
        QuanLyCauThuDataContext db = new QuanLyCauThuDataContext();

        public frmThongKePrinter(int maCT)
        {
            InitializeComponent();
            _maCT = maCT;
        }

        private void frmThongKePrinter_Load(object sender, EventArgs e)
        {
            LoadData();
            ReportParameter[] prm = new ReportParameter[1];
            prm[0] = new ReportParameter("NguoiDung", frmDangNhap.name);

            reportViewer1.LocalReport.SetParameters(prm);
            this.reportViewer1.RefreshReport();

        }

        private void LoadData()
        {
            var data = (from t in db.THONGKEs
                        join ct in db.CAUTHUs on t.MaCT equals ct.MaCT
                        where t.MaCT == _maCT
                        select new
                        {
                            ct.TenCauThu,
                            t.MuaGiai,
                            t.SoLanRaSan,
                            t.SoBanThang,
                            t.SoKienTao,
                            t.TheVang,
                            t.TheDo
                        }).ToList();

            if (data.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để in!", "Thông báo");
                this.Close();
                return;
            }

            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.ReportPath = "ThongKe.rdlc";

            // SỬA Ở ĐÂY: Đổi tên DataSource thành "DataSet1"
            ReportDataSource rds = new ReportDataSource("DataSet1", data);
            reportViewer1.LocalReport.DataSources.Add(rds);

            reportViewer1.RefreshReport();
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }
    }
}