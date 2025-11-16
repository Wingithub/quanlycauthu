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

            // Kiểm tra dữ liệu trống
            if (string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhauMoi) || string.IsNullOrEmpty(xacNhan))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra mật khẩu xác nhận
            if (matKhauMoi != xacNhan)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Tìm tài khoản
            var user = db.DANGNHAPs.FirstOrDefault(u => u.TenDangNhap == tenDangNhap);
            if (user == null)
            {
                MessageBox.Show("Tên đăng nhập không tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Cập nhật mật khẩu mới
            user.MatKhau = matKhauMoi;
            db.SubmitChanges();

            MessageBox.Show("Cập nhật mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void btnQuayVe_Click(object sender, EventArgs e)
        {
            this.Close();
            frmDangNhap fr = new frmDangNhap();
            fr.ShowDialog();


        }
    }
}
