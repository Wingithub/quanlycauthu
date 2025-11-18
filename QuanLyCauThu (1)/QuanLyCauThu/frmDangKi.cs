using System;
using System.Linq;
using System.Windows.Forms;
using Sunny.UI;

namespace QuanLyCauThu
{
    public partial class frmDangKi : UIForm
    {
        QuanLyCauThuDataContext db = new QuanLyCauThuDataContext();

        public frmDangKi()
        {
            InitializeComponent();
        }

        private void frmDangKi_Load(object sender, EventArgs e)
        {
            // Thêm các quyền vào combobox
            cboQuyen.Items.Add("User");
            cboQuyen.Items.Add("Admin");
            cboQuyen.SelectedIndex = 0; 
        }

        private void lblUser_Click(object sender, EventArgs e)
        {

        }

        private void btnQuayVe_Click(object sender, EventArgs e)
        {
            this.Close();
            frmDangNhap fr = new frmDangNhap();
            fr.ShowDialog();
        }

        private void btnTaoTK_Click(object sender, EventArgs e)
        {
            string hoTen = txtHoTen.Text.Trim();
            string tenDangNhap = txtUser.Text.Trim();
            string matKhau = txtPassword.Text.Trim();
            string xacNhan = txtCheckPassAgain.Text.Trim();

            // Kiểm validation
            if (string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(tenDangNhap) ||
           string.IsNullOrEmpty(matKhau) || string.IsNullOrEmpty(xacNhan))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            if (cboQuyen.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn quyền cho tài khoản.", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string quyen = cboQuyen.SelectedItem.ToString();

           
            if (matKhau != xacNhan)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp.", "Lỗi", MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
                return;
            }

           
            if (matKhau.Length < 3)
            {
                MessageBox.Show("Mật khẩu phải có ít nhất 3 ký tự.", "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var userExist = db.DANGNHAPs.FirstOrDefault(u => u.TenDangNhap == tenDangNhap);
            if (userExist != null)
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại, vui lòng chọn tên khác.", "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
               
                string hashedPassword = PasswordHasher.HashPassword(matKhau);

                // Thêm user mới
                DANGNHAP newUser = new DANGNHAP()
                {
                    HoTen = hoTen,
                    TenDangNhap = tenDangNhap,
                    MatKhau = hashedPassword, // Lưu mật khẩu đã mã hóa
                    Quyen = quyen
                };

                db.DANGNHAPs.InsertOnSubmit(newUser);
                db.SubmitChanges();

                MessageBox.Show("Đăng ký thành công!", "Thông báo", MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                this.Close();
                frmDangNhap dangNhap = new frmDangNhap();
                dangNhap.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi đăng ký: {ex.Message}", "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}