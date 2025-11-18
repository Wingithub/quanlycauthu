using System;
using System.Data;
using System.Drawing;
using System.Linq;
using Sunny.UI;


using System.Windows.Forms;

namespace QuanLyCauThu.Forms
{
    public partial class chfrmLichTap : UIForm
    {
        QuanLyCauThuDataContext db = new QuanLyCauThuDataContext();

        public chfrmLichTap()
        {
            InitializeComponent();
        }

        private void chfrmLichTap_Load(object sender, EventArgs e)
        {
            LoadData();
            
        }
        public void LoadDataPublic()
        {
            LoadData();
        }


        private void LoadData()
        {
            // 1. Lấy dữ liệu thô từ SQL (KHÔNG format)
            var raw = (
                from d in db.LICHTAPs
                join nv in db.NHANVIENs
                    on d.HLVPhuTrach equals nv.MaNV into tmp
                from nv in tmp.DefaultIfEmpty()
                select new
                {
                    d.MaLich,
                    d.NgayTap,
                    d.GioBatDau,
                    d.GioKetThuc,
                    d.NoiDungTap,
                    d.DiaDiem,
                    HLVPhuTrach = nv != null ? nv.HoTen : "",
                    d.GhiChu
                }
            ).ToList();

            // 2. Format sau khi đã có dữ liệu
            uiDataGridView1.DataSource = raw.Select(x => new
            {
                x.MaLich,
                NgayTap = x.NgayTap.ToString("dd/MM/yyyy"),
                GioBatDau = x.GioBatDau.ToString(@"hh\:mm"),
                GioKetThuc = x.GioKetThuc.ToString(@"hh\:mm"),
                x.NoiDungTap,
                x.DiaDiem,
                x.HLVPhuTrach,
                x.GhiChu
            }).ToList();

            // 3. Set header
            uiDataGridView1.Columns[0].HeaderText = "Mã lịch";
            uiDataGridView1.Columns[1].HeaderText = "Ngày";
            uiDataGridView1.Columns[2].HeaderText = "Bắt đầu";
            uiDataGridView1.Columns[3].HeaderText = "Kết thúc";
            uiDataGridView1.Columns[4].HeaderText = "Nội dung";
            uiDataGridView1.Columns[5].HeaderText = "Địa điểm";
            uiDataGridView1.Columns[6].HeaderText = "HLV";
            uiDataGridView1.Columns[7].HeaderText = "Ghi chú";
        }


        private void uiDataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
            
        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            if (uiDataGridView1.CurrentRow != null)
            {
                int maLich = Convert.ToInt32(uiDataGridView1.CurrentRow.Cells[0].Value);
                frmChiTietLT chitietLT = new frmChiTietLT(maLich);
                chitietLT.ShowDialog(); // Mở form chi tiết dạng popup
            }
            else
            {
                MessageBox.Show("Vui lòng chọn cầu thủ trong danh sách!", "Thông báo");
            }
            LoadData();
        }

        private void uibtnSucKhoePrinter_Click(object sender, EventArgs e)
        {

        }
    }
}
