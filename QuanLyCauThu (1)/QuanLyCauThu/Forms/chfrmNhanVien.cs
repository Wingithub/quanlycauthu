using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sunny.UI;

namespace QuanLyCauThu.Forms
{
    public partial class chfrmNhanVien : UIForm
    {
        QuanLyCauThuDataContext db = new QuanLyCauThuDataContext();
        public chfrmNhanVien()
        {
            InitializeComponent();
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            LoadTheme();
            LoadData();
        }

        private void LoadTheme()
        {
            foreach (Control control in this.Controls)
            {
                if (control is Sunny.UI.UIButton uiBtn)
                {
                    uiBtn.BackColor = ThemeColor.PrimaryColor;
                    uiBtn.ForeColor = Color.White;
                    uiBtn.FillColor = ThemeColor.PrimaryColor;
                    uiBtn.RectColor = ThemeColor.SecondaryColor;
                    uiBtn.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular);
                }

                else if (control.GetType() == typeof(Button))
                {
                    control.Enabled = false;
                    Button btn = (Button)control;
                    btn.BackColor = ThemeColor.PrimaryColor;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.BorderColor = ThemeColor.SecondaryColor;
                }
            }

        }
        private void LoadData()
        {
            uiDataGridView1.DataSource = (
                from d in db.NHANVIENs
                select new
                {
                    d.MaNV,
                    d.HoTen,
                    d.NgaySinh,
                    d.ChucVu,
                    d.Luong,
                    d.QuocTich
                }
            
             );
            uiDataGridView1.Columns[0].Visible = false; // ẩn cột mã
            uiDataGridView1.Columns[1].HeaderText = "Tên";
            uiDataGridView1.Columns[2].HeaderText = "Ngày sinh";
            uiDataGridView1.Columns[3].HeaderText = "Chức vụ";
            uiDataGridView1.Columns[4].HeaderText = "Lương";
            uiDataGridView1.Columns[5].HeaderText = "Quốc tịch";
        }
        private void uibtnSucKhoe_Click(object sender, EventArgs e)
        {

        }

        private void uibtnChiTiet_Click(object sender, EventArgs e)
        {
            if (uiDataGridView1.CurrentRow != null)
            {
                int maNV = Convert.ToInt32(uiDataGridView1.CurrentRow.Cells[0].Value);
                frmChiTietNV chitietNhanVien = new frmChiTietNV(maNV);
                chitietNhanVien.ShowDialog(); // Mở form chi tiết dạng popup
            }
            else
            {
                MessageBox.Show("Vui lòng chọn cầu thủ trong danh sách!", "Thông báo");
            }
            LoadData();
        }

        private void uiPanel1_Click(object sender, EventArgs e)
        {

        }
    }
}
