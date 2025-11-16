using Sunny.UI;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QuanLyCauThu
{
    public partial class frmThongKeCT : UIForm
    {
        QuanLyCauThuDataContext db = new QuanLyCauThuDataContext();
        private int _maCT;

        string fileImageName = null;
        string defaultImage = "D:\\QuanLyCauThu\\QuanLyCauThu\\Images\\default.png";

        string pathDestination = @"D:\QuanLyCauThu\QuanLyCauThu\";
        public frmThongKeCT(int maCT)
        {
            InitializeComponent();
            _maCT = maCT;
        }

        private void frmThongKeCT_Load(object sender, EventArgs e)
        {
            if (PhanQuyen.CoQuyen("User"))
            {
                uibtnThem.Enabled = false;
                uibtnXoa.Enabled = false;
                uibtnSua.Enabled = false;
                uibtnSuaAnh.Enabled = false;
                uibtnXoaAnh.Enabled = false;
            }
            LoadData(_maCT);

        }
        private void LoadData(int maCT)
        {
            using (QuanLyCauThuDataContext db = new QuanLyCauThuDataContext())
            {
                var tk = (from t in db.THONGKEs
                          join ct in db.CAUTHUs on t.MaCT equals ct.MaCT
                          where t.MaCT == maCT
                          select new
                          {
                              t.MuaGiai,
                              ct.TenCauThu,
                              t.SoLanRaSan,
                              t.SoBanThang,
                              t.SoKienTao,
                              t.TheVang,
                              t.TheDo,
                          }).FirstOrDefault();

                if (tk != null)
                {
                    uilblNam.Text = tk.MuaGiai;
                    uitxtTenCT.Text = tk.TenCauThu;
                    uitxtSoTranDau.Text = tk.SoLanRaSan.ToString();
                    uitxtGoals.Text = tk.SoBanThang.ToString();
                    uitxtAssissts.Text = tk.SoKienTao.ToString();
                    uitxtYellow.Text = tk.TheVang.ToString();
                    uitxtRed.Text = tk.TheDo.ToString();

                    // Lấy cầu thủ để load ảnh
                    var cauThu = db.CAUTHUs.FirstOrDefault(c => c.MaCT == maCT);

                    string pathImage = null;
                    if (cauThu != null && !string.IsNullOrEmpty(cauThu.AnhCauThu))
                    {
                        pathImage = System.IO.Path.Combine(pathDestination, cauThu.AnhCauThu);
                    }

                    if (!string.IsNullOrEmpty(pathImage) && System.IO.File.Exists(pathImage))
                    {
                        picCauThu.Image = Image.FromFile(pathImage);
                    }
                    else
                    {
                        picCauThu.Image = Image.FromFile(defaultImage);
                    }
                }
                else
                {
                    MessageBox.Show("Không tìm thấy thống kê cầu thủ!");
                }
            }
        }

        private void uibtnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void uibtnThem_Click(object sender, EventArgs e)
        {
            try
            {
                using (QuanLyCauThuDataContext db = new QuanLyCauThuDataContext())
                {
                    var existing = db.THONGKEs.FirstOrDefault(t => t.MaCT == _maCT);
                    if (existing != null)
                    {
                        MessageBox.Show("Cầu thủ này đã có thống kê! Vui lòng sửa để cập nhật.");
                        return;
                    }

                    THONGKE tk = new THONGKE
                    {
                        MaCT = _maCT,
                        SoLanRaSan = int.Parse(uitxtSoTranDau.Text),
                        SoBanThang = int.Parse(uitxtGoals.Text),
                        SoKienTao = int.Parse(uitxtAssissts.Text),
                        TheVang = int.Parse(uitxtYellow.Text),
                        TheDo = int.Parse(uitxtRed.Text)
                    };

                    db.THONGKEs.InsertOnSubmit(tk);
                    db.SubmitChanges();

                    MessageBox.Show("Thêm thống kê thành công!");
                    LoadData(_maCT); // load lại dữ liệu lên TextBox
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
        private void uibtnSua_Click(object sender, EventArgs e)
        {
            try
            {
                var tk = db.THONGKEs.FirstOrDefault(t => t.MaCT == _maCT);
                if (tk == null)
                {
                    MessageBox.Show("Cầu thủ chưa có thống kê! Vui lòng thêm trước.", "Thông báo");
                    return;
                }

                tk.SoLanRaSan = int.Parse(uitxtSoTranDau.Text);
                tk.SoBanThang = int.Parse(uitxtGoals.Text);
                tk.SoKienTao = int.Parse(uitxtAssissts.Text);
                tk.TheVang = int.Parse(uitxtYellow.Text);
                tk.TheDo = int.Parse(uitxtRed.Text);

                db.SubmitChanges();
                MessageBox.Show("Cập nhật thống kê thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void uibtnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                var tk = db.THONGKEs.FirstOrDefault(t => t.MaCT == _maCT);
                var cauThu = db.CAUTHUs.FirstOrDefault(c => c.MaCT == _maCT);

                if (tk == null)
                {
                    MessageBox.Show("Cầu thủ chưa có thống kê để xóa!", "Thông báo");
                    return;
                }

                if (MessageBox.Show("Bạn có chắc muốn xóa thống kê của cầu thủ này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    db.THONGKEs.DeleteOnSubmit(tk);
                    db.SubmitChanges();
                    MessageBox.Show("Xóa thống kê thành công!");

                    // Xóa TextBox
                    uitxtSoTranDau.Text = "";
                    uitxtGoals.Text = "";
                    uitxtAssissts.Text = "";
                    uitxtYellow.Text = "";
                    uitxtRed.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }

        }

        private void uibtnSuaAnh_Click(object sender, EventArgs e)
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

        private void uibtnPrinter_Click(object sender, EventArgs e)
        {
            using (QuanLyCauThuDataContext db = new QuanLyCauThuDataContext())
            {
                var tk = db.THONGKEs.FirstOrDefault(t => t.MaCT == _maCT);

                if (tk == null)
                {
                    MessageBox.Show("Không có dữ liệu thống kê để in!");
                    return;
                }

                // Truyền _maCT vào form report
                frmThongKePrinter frm = new frmThongKePrinter(_maCT);
                frm.ShowDialog();
            }
        }


    }

}
