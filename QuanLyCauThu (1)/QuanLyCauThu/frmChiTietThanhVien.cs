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

namespace QuanLyCauThu
{
    public partial class frmChiTietThanhVien : UIForm
    {
        QuanLyCauThuDataContext db = new QuanLyCauThuDataContext();
        public string MSSV;
        string fileImageName = null;
        string defaultImage = "D:\\QuanLyCauThu\\QuanLyCauThu\\Images\\default.png";

        string pathDestination = @"D:\QuanLyCauThu\QuanLyCauThu\";
        public frmChiTietThanhVien(string MSSV)
        {
            InitializeComponent();
            this.MSSV = MSSV;
        }

        private void frmChiTietThanhVien_Load(object sender, EventArgs e)
        {
            LoadData();

        }
        private void LoadData()
        {
            var thanhVien = db.THANHVIENs.FirstOrDefault(c => c.MSSV == MSSV);
            if (thanhVien != null)
            {
                fileImageName = thanhVien.AnhThanhVien;

                string pathImage = !string.IsNullOrEmpty(thanhVien.AnhThanhVien)
                    ? pathDestination + thanhVien.AnhThanhVien.ToString()
                    : null;

                if ((!string.IsNullOrEmpty(pathImage))
                    && System.IO.File.Exists(pathImage))
                {
                    picThanhVien.Image = Image.FromFile(pathImage);
                }
                else
                {
                    picThanhVien.Image = Image.FromFile(defaultImage); // hoặc ảnh mặc định
                }
            }
            else
            {
                picThanhVien.Image = Image.FromFile(defaultImage);
                fileImageName = null;
            }

        }

        private void uibtnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
