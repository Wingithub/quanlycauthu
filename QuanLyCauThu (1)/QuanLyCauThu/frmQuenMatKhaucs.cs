using System;
using System.Linq;
using System.Windows.Forms;
using Sunny.UI;

namespace QuanLyCauThu
{
    public partial class frmQuenMatKhaucs : UIForm
    {
        QuanLyCauThuDataContext db = new QuanLyCauThuDataContext();
        public frmQuenMatKhaucs()
        {
            InitializeComponent();
        }

        private void frmQuenMatKhaucs_Load(object sender, EventArgs e)
        {

        }

        private void btnCapNhatPass_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtUser.Text.Trim();
            string matKhauMoi = txtNewPassWord.Text.Trim();
            string xacNhan = txtXacNhan.Text.Trim();

           
            if (string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhauMoi) || string.IsNullOrEmpty(xacNhan))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            if (matKhauMoi.Length < 3)
            {
                MessageBox.Show("Mật khẩu phải có ít nhất 3 ký tự.", "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

           
            if (matKhauMoi != xacNhan)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp.", "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

           
            var user = db.DANGNHAPs.FirstOrDefault(u => u.TenDangNhap == tenDangNhap);
            if (user == null)
            {
                MessageBox.Show("Tên đăng nhập không tồn tại.", "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                
                string hashedPassword = PasswordHasher.HashPassword(matKhauMoi);

               
                user.MatKhau = hashedPassword;
                db.SubmitChanges();

                MessageBox.Show("Cập nhật mật khẩu thành công!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật mật khẩu: {ex.Message}", "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnQuayVe_Click(object sender, EventArgs e)
        {
            this.Close();
            frmDangNhap fr = new frmDangNhap();
            fr.ShowDialog();
        }
    }
}