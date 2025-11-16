using System;
using System.Linq;
using System.Windows.Forms;
using Sunny.UI;

namespace QuanLyCauThu
{
    public partial class frmDangNhap : UIForm
    {
        QuanLyCauThuDataContext db = new QuanLyCauThuDataContext();
        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void frmDangNhap_Load(object sender, EventArgs e)
        {
        }
       
        //btnDangNhap
        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thông báo", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra trong database
            var user = db.DANGNHAPs
                         .FirstOrDefault(u => u.TenDangNhap == username && u.MatKhau == password);

            if (user != null)
            {
                PhanQuyen.TenDangNhap = user.TenDangNhap;
                PhanQuyen.HoTen = user.HoTen;
                PhanQuyen.Quyen = user.Quyen;

                MessageBox.Show($"Xin chào {user.HoTen}! Quyền: {user.Quyen}",
                                "Đăng nhập thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Hide();
                Main mainForm = new Main();
                mainForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng.", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void btnDangKi_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmDangKi dangKi = new frmDangKi();
            dangKi.Show();

        }

        private void linkLblQuenMK_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            frmQuenMatKhaucs quenmatkhau = new frmQuenMatKhaucs();
            quenmatkhau.Show();
        }

       
    }
}
