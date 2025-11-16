using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCauThu.Forms
{
    public partial class frmChiTietLT : Sunny.UI.UIForm
    {
        QuanLyCauThuDataContext db = new QuanLyCauThuDataContext();
        public int maLT; // Mã lịch được truyền vào
      

        public frmChiTietLT(int maLich)
        {
            InitializeComponent();
            maLT = maLich;
        }

        private void frmChiTietLT_Load(object sender, EventArgs e)
        {
            if (PhanQuyen.CoQuyen("User"))
            {
                uibtnThem.Enabled = false;
                uibtnXoa.Enabled = false;
                uibtnSua.Enabled = false;
               
            }
            LoadData();
        }

        private void LoadData()
        {
            var lich = db.LICHTAPs.FirstOrDefault(c => c.MaLich == maLT);
            if (lich != null)
            {
                uitxtND.Text = lich.NoiDungTap ?? "";

                // HLV
                if (lich.HLVPhuTrach.HasValue)
                {
                    var hlv = db.NHANVIENs.FirstOrDefault(nv => nv.MaNV == lich.HLVPhuTrach.Value);
                    uitxtHLV.Text = hlv?.HoTen ?? "";
                }
                else
                    uitxtHLV.Text = "";

                // Ngày và giờ
                uitxtDay.Text = lich.NgayTap.ToString("dd/MM/yyyy");
                uitxtBegin.Text = lich.GioBatDau.ToString(@"hh\:mm");
                uitxtFinish.Text = lich.GioKetThuc.ToString(@"hh\:mm");

                uitxtLocation.Text = lich.DiaDiem ?? "";
                uitxtNote.Text = lich.GhiChu ?? "";
            }
            else
            {
                uitxtND.Text = "";
                uitxtHLV.Text = "";
                uitxtDay.Text = "";
                uitxtBegin.Text = "";
                uitxtFinish.Text = "";
                uitxtLocation.Text = "";
                uitxtNote.Text = "";
            }
        }
        private int? GetHLVIdByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;

            var hlv = db.NHANVIENs.FirstOrDefault(n => n.HoTen == name);
            return hlv?.MaNV;
        }

        private void uibtnThem_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("Xác nhận thêm lịch tập?",
                                "Thêm lịch tập",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (res == DialogResult.Yes)
            {
                try
                {
                    LICHTAP newLT = new LICHTAP
                    {
                        NoiDungTap = uitxtND.Text,
                        HLVPhuTrach = GetHLVIdByName(uitxtHLV.Text),
                        NgayTap = DateTime.Parse(uitxtDay.Text),
                        GioBatDau = TimeSpan.Parse(uitxtBegin.Text),
                        GioKetThuc = TimeSpan.Parse(uitxtFinish.Text),
                        DiaDiem = uitxtLocation.Text,
                        GhiChu = uitxtNote.Text
                    };

                    db.LICHTAPs.InsertOnSubmit(newLT);
                    db.SubmitChanges();

                    MessageBox.Show("Thêm lịch tập thành công!");
                    this.Close(); // frmLichTap load lại
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi thêm lịch tập: " + ex.Message);
                }
            }
        }


        private void uibtnSua_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("Xác nhận sửa lịch tập?",
                                "Sửa lịch tập",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (res == DialogResult.Yes)
            {
                try
                {
                    var lich = db.LICHTAPs.FirstOrDefault(c => c.MaLich == maLT);

                    if (lich != null)
                    {
                        lich.NoiDungTap = uitxtND.Text;
                        lich.HLVPhuTrach = GetHLVIdByName(uitxtHLV.Text);
                        lich.NgayTap = DateTime.Parse(uitxtDay.Text);
                        lich.GioBatDau = TimeSpan.Parse(uitxtBegin.Text);
                        lich.GioKetThuc = TimeSpan.Parse(uitxtFinish.Text);
                        lich.DiaDiem = uitxtLocation.Text;
                        lich.GhiChu = uitxtNote.Text;

                        db.SubmitChanges();
                        MessageBox.Show("Cập nhật lịch tập thành công!");
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi sửa lịch tập: " + ex.Message);
                }
            }
        }


        private void uibtnXoa_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("Bạn có chắc muốn xóa lịch tập này?",
                                "Xóa lịch tập",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (res == DialogResult.Yes)
            {
                try
                {
                    var lich = db.LICHTAPs.FirstOrDefault(c => c.MaLich == maLT);

                    if (lich != null)
                    {
                        db.LICHTAPs.DeleteOnSubmit(lich);
                        db.SubmitChanges();

                        MessageBox.Show("Xóa lịch tập thành công!");
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa lịch tập: " + ex.Message);
                }
            }
        }

        private void uibtnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
