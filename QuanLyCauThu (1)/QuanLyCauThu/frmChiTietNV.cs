using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Sunny.UI.UIRuler;


namespace QuanLyCauThu
{
    public partial class frmChiTietNV : UIForm
    {
        QuanLyCauThuDataContext db = new QuanLyCauThuDataContext();
        public int maNV;
        string fileImageName = null;
        string defaultImage = "D:\\QuanLyCauThu\\QuanLyCauThu\\Images\\default.png";

        string pathDestination = @"D:\QuanLyCauThu\QuanLyCauThu\";
        public frmChiTietNV()
        {
            InitializeComponent();
            
        }
        public frmChiTietNV(int maNV)
        {
            InitializeComponent();
            this.maNV = maNV;
        }

        private void frmChiTietNV_Load(object sender, EventArgs e)
        {
            if (PhanQuyen.CoQuyen("User"))
            {
                uibtnThem.Enabled = false;
                uibtnXoa.Enabled = false;
                uibtnSua.Enabled = false;
                uibtnSuaAnh.Enabled = false;
                uibtnXoaAnh.Enabled = false;
            }
            LoadData();
            

        }
        private void LoadData()
        {
            var nhanVien = db.NHANVIENs.FirstOrDefault(c => c.MaNV == maNV);
            if (nhanVien != null)
            {
                
                uitxtTen.Text = nhanVien.HoTen;
                uitxtChucVu.Text = nhanVien.ChucVu;
                uitxtDateOfBirth.Text = nhanVien.NgaySinh?.ToString("dd/MM/yyyy");
                uitxtLuong.Text = nhanVien.Luong.ToString();

                uitxtQuocTich.Text = nhanVien.QuocTich;

                fileImageName = nhanVien.AnhNhanVien;
                string pathImage = !string.IsNullOrEmpty(nhanVien.AnhNhanVien)
                    ? pathDestination + nhanVien.AnhNhanVien.ToString()
                    : null;

                if ((!string.IsNullOrEmpty(pathImage))
                    && System.IO.File.Exists(pathImage))
                {
                    picNhanVien.Image = Image.FromFile(pathImage);
                }
                else
                {
                    picNhanVien.Image = Image.FromFile(defaultImage); // hoặc ảnh mặc định
                }
            }
            else
            {
                // Thêm mới → xóa trắng các textbox
                uitxtTen.Text = "";
                uitxtChucVu.Text = "";
                uitxtDateOfBirth.Text = "";
                uitxtLuong.Text = "";
                uitxtQuocTich.Text = "";

                picNhanVien.Image = Image.FromFile(defaultImage);
                fileImageName = null;
            }

        }

        private void uibtnThem_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("Xác nhận thêm cầu thủ", "Thêm cầu thủ ",
                               MessageBoxButtons.YesNo);
            if (res == DialogResult.Yes)
            {

                try
                {
                    NHANVIEN newNV = new NHANVIEN
                    {
                        HoTen = uitxtTen.Text,
                        ChucVu = uitxtChucVu.Text,
                        NgaySinh = DateTime.TryParse(uitxtDateOfBirth.Text, out DateTime ns) ? ns : (DateTime?)null,
                        Luong = decimal.Parse(uitxtLuong.Text),
                        QuocTich = uitxtQuocTich.Text,
                        // add Ảnh cầu thủ
                        AnhNhanVien = fileImageName

                    };

                    db.NHANVIENs.InsertOnSubmit(newNV);
                    db.SubmitChanges();
                    MessageBox.Show("Thêm cầu thủ thành công!");
                    this.Close(); // Đóng form → DataGridView form chính sẽ refresh
                }

                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi thêm cầu thủ: " + ex.Message);
                }
            }


        }

        private void uibtnSua_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("Xác nhận sửa nhân viên?", "Sửa nhân viên",
                               MessageBoxButtons.YesNo);
            if (res == DialogResult.Yes)
            {
                try
                {
                    var nv = db.NHANVIENs.FirstOrDefault(c => c.MaNV == maNV);
                    if (nv != null)
                    {
                        nv.HoTen = uitxtTen.Text;
                        nv.ChucVu = uitxtChucVu.Text;
                        nv.NgaySinh = DateTime.TryParse(uitxtDateOfBirth.Text, out DateTime ns) ? ns : (DateTime?)null;
                        nv.Luong = decimal.Parse(uitxtLuong.Text);
                        nv.QuocTich = uitxtQuocTich.Text;
                        nv.AnhNhanVien = fileImageName;

                        db.SubmitChanges();
                        MessageBox.Show("Cập nhật nhân viên thành công!");
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi sửa nhân viên: " + ex.Message);
                }
            }
        }

        private void uibtnXoa_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("Bạn có chắc muốn xóa nhân viên này?", "Xóa nhân viên",
                               MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (res == DialogResult.Yes)
            {
                try
                {
                    var nv = db.NHANVIENs.FirstOrDefault(c => c.MaNV == maNV);
                    if (nv != null)
                    {
                        db.NHANVIENs.DeleteOnSubmit(nv);
                        db.SubmitChanges();
                        MessageBox.Show("Đã xóa nhân viên.");
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa nhân viên: " + ex.Message);
                }
            }
        }

        // Chọn ảnh nhân viên
        private void uibtnThemAnh_Click(object sender, EventArgs e)
        {

        }

        private void uibtnSuaAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string fileName = Path.GetFileName(ofd.FileName);
                string destPath = Path.Combine(pathDestination, fileName);

                if (!File.Exists(destPath))
                    File.Copy(ofd.FileName, destPath);

                picNhanVien.Image = Image.FromFile(destPath);
                fileImageName = fileName;
            }
        }

        private void uibtnXoaAnh_Click(object sender, EventArgs e)
        {

            if (picNhanVien.Image != null)
            {
                picNhanVien.Image.Dispose();
                picNhanVien.Image = null;
            }
            picNhanVien.Image = Image.FromFile(defaultImage);
            fileImageName = null;
        }

        private void uibtnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
