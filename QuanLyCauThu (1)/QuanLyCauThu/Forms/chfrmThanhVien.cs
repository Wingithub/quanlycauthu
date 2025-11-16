using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sunny.UI;

namespace QuanLyCauThu.Forms
{
    public partial class chfrmThanhVien : UIForm
    {
        QuanLyCauThuDataContext db = new QuanLyCauThuDataContext();
        public chfrmThanhVien()
        {
            InitializeComponent();
        }

        private void chfrmThanhVien_Load(object sender, EventArgs e)
        {
            LoadData();

        }
        private void LoadData()
        {

            uiDataGridView1.DataSource = (
            from d in db.THANHVIENs
            select new
            {
                d.MSSV,
                d.Ten,
                d.PhanCong
            }

         );
            uiDataGridView1.Columns[0].HeaderText = "MSVV"; // ẩn cột mã
            uiDataGridView1.Columns[1].HeaderText = "Tên";
            uiDataGridView1.Columns[2].HeaderText = "Phân công"; 
        }
        private void uiDataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void uibtnXem_Click(object sender, EventArgs e)
        {
            if (uiDataGridView1.CurrentRow != null)
            {
                string MSSV = (uiDataGridView1.CurrentRow.Cells["MSSV"].Value)?.ToString();
                
                frmChiTietThanhVien chitiet = new frmChiTietThanhVien(MSSV);
                chitiet.ShowDialog(); // Mở form chi tiết dạng popup
            }
            else
            {
                MessageBox.Show("Vui lòng chọn cầu thủ trong danh sách!", "Thông báo");
            }
            LoadData();
        }
    }
}
