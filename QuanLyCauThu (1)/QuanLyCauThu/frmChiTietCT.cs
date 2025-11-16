using QuanLyCauThu.Forms;
using Sunny.UI;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace QuanLyCauThu
{
    public partial class frmChiTietCT : UIForm
    {

        public int maCT;
       
        QuanLyCauThuDataContext db = new QuanLyCauThuDataContext();
        string fileImageName = null;
        string defaultImage = "D:\\QuanLyCauThu\\QuanLyCauThu\\Images\\default.png";

        string pathDestination = @"D:\QuanLyCauThu\QuanLyCauThu\";

        public frmChiTietCT(int maCT)
        {
            InitializeComponent();
            this.maCT = maCT;
        }
        private void frmChiTietCT_Load(object sender, EventArgs e)
        {
            LoadData();
            if (PhanQuyen.CoQuyen("User"))
            {
                uibtnThem.Enabled = false;
                uibtnXoa.Enabled = false;
                uibtnSua.Enabled = false;
                uibtnSuaAnh.Enabled = false;
                uibtnXoaAnh.Enabled = false;
            }

        }
        private void LoadData()
        {
            var cauThu = db.CAUTHUs.FirstOrDefault(c => c.MaCT == maCT);
            if (cauThu != null)
            {
                uitxtMaCT.Text = cauThu.MaCT.ToString();
                uitxtTenCT.Text = cauThu.TenCauThu;
                uitxtCaoNang.Text = cauThu.ChieuCao_CanNang;
                uitxtDateOfBirth.Text = cauThu.NgaySinh?.ToString("dd/MM/yyyy");
                uitxtSoAo.Text = cauThu.SoAo.ToString();
                uitxtPos.Text = cauThu.ViTri;
                uitxtQuocTich.Text = cauThu.QuocTich;

                fileImageName = cauThu.AnhCauThu;

                string pathImage = !string.IsNullOrEmpty(cauThu.AnhCauThu)
                    ? pathDestination + cauThu.AnhCauThu.ToString()
                    : null;

                if ((!string.IsNullOrEmpty(pathImage))
                    && System.IO.File.Exists(pathImage))
                {
                    picCauThu.Image = Image.FromFile(pathImage);
                }
                else
                {
                    picCauThu.Image = Image.FromFile(defaultImage); // hoặc ảnh mặc định
                }
            }
            else
            {
                // Thêm mới → xóa trắng các textbox
                uitxtMaCT.Text = "";
                uitxtTenCT.Text = "";
                uitxtCaoNang.Text = "";
                uitxtDateOfBirth.Text = "";
                uitxtSoAo.Text = "";
                uitxtPos.Text = "";
                uitxtQuocTich.Text = "";

                picCauThu.Image = Image.FromFile(defaultImage);
                fileImageName = null;
            }

        }
       
        private void uibtnThoat_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void uibtnThem_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("Xác nhận thêm cầu thủ","Thêm cầu thủ ", 
                                MessageBoxButtons.YesNo);
            if (res == DialogResult.Yes)
            {

                try
                {
                    CAUTHU newCT = new CAUTHU
                    {
                        TenCauThu = uitxtTenCT.Text,
                        ChieuCao_CanNang = uitxtCaoNang.Text,
                        NgaySinh = DateTime.TryParse(uitxtDateOfBirth.Text, out DateTime ns) ? ns : (DateTime?)null,
                        SoAo = (byte)int.Parse(uitxtSoAo.Text),
                        ViTri = uitxtPos.Text,
                        QuocTich = uitxtQuocTich.Text,
                        // add Ảnh cầu thủ
                        AnhCauThu = fileImageName

                    };

                    db.CAUTHUs.InsertOnSubmit(newCT);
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

        private void uibtbSua_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("Xác nhận sửa cầu thủ", "Sửa cầu thủ ",
                                MessageBoxButtons.YesNo);
            if (res == DialogResult.Yes)
            {

                var ct = db.CAUTHUs.FirstOrDefault(c => c.MaCT == maCT);
                if (ct != null)
                {
                    try
                    {
                        ct.TenCauThu = uitxtTenCT.Text;
                        ct.ChieuCao_CanNang = uitxtCaoNang.Text;
                        ct.NgaySinh = DateTime.TryParse(uitxtDateOfBirth.Text, out DateTime ns) ? ns : (DateTime?)null;
                        ct.SoAo = (byte)int.Parse(uitxtSoAo.Text);
                        ct.ViTri = uitxtPos.Text;
                        ct.QuocTich = uitxtQuocTich.Text;
                        ct.AnhCauThu = fileImageName;

                        db.SubmitChanges();
                        MessageBox.Show("Cập nhật cầu thủ thành công!");
                        this.Close(); // Đóng form → DataGridView form chính sẽ refresh
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi sửa cầu thủ: " + ex.Message);
                    }
                }
            }
        }

        private void uibtnXoa_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("Xác nhận xóa cầu thủ", "Xóa cầu thủ ",
                               MessageBoxButtons.YesNo);
            if (res == DialogResult.Yes)
            {

                var ct = db.CAUTHUs.FirstOrDefault(c => c.MaCT == maCT);
                if (ct != null)
                {
                    DialogResult dr = MessageBox.Show("Bạn có chắc muốn xóa cầu thủ này?", "Xác nhận", MessageBoxButtons.YesNo);
                    if (dr == DialogResult.Yes)
                    {
                        db.CAUTHUs.DeleteOnSubmit(ct);
                        db.SubmitChanges();
                        MessageBox.Show("Đã xóa cầu thủ.");
                        this.Close(); // Đóng form → DataGridView form chính sẽ refresh
                    }
                }
            }

        }

        private void picCauThu_Click(object sender, EventArgs e)
        {

        }

        private void uibtnThemAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string selectedFile = ofd.FileName;
                string fileName = Path.GetFileName(selectedFile);
                string destPath = Path.Combine(pathDestination, fileName);

                if (!File.Exists(destPath))
                    File.Copy(selectedFile, destPath);

                picCauThu.Image = Image.FromFile(destPath);
                fileImageName = fileName; // Lưu DB
            }

        }

        private void uibtnXoaAnh_Click(object sender, EventArgs e)
        {
            if (picCauThu.Image != null)
            {
                picCauThu.Image.Dispose();
                picCauThu.Image = null;
            }

            // Gán ảnh mặc định
            picCauThu.Image = Image.FromFile(defaultImage);
            fileImageName = null; // trở về ảnh mặc định
        }

        private void uiSymbtnPrevious_Click(object sender, EventArgs e)
        {

        }

        private void uiSymbtnNext_Click(object sender, EventArgs e)
        {

        }
    }
}
