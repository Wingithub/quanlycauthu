using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Windows.Forms;


namespace QuanLyCauThu
{
    public partial class frmHopDongCT : UIForm
    {
        
        QuanLyCauThuDataContext db = new QuanLyCauThuDataContext();
      
        List<HOPDONG> dsHD;
        public int maCT;
        int index = 0;
        int maCTFilter = 0;
     
        public frmHopDongCT(int maCT)
        {
            InitializeComponent();
            maCTFilter = maCT;
            this.maCT = maCT;
        }

        private void frmHopDongCT_Load(object sender, EventArgs e)
        {
            if (PhanQuyen.CoQuyen("User"))
            {
                uibtnThem.Enabled = false;
                uibtnXoa.Enabled = false;
                uibtnSua.Enabled = false;
                
            }
            if (maCTFilter != 0)
            {
                dsHD = db.HOPDONGs.Where(h => h.MaCT == maCTFilter).ToList();
            }
            else
            {
                dsHD = db.HOPDONGs.ToList();
            }

            LoadData();
           

        }

        private void LoadData()
        {
            if (dsHD == null || dsHD.Count == 0) return;

            var hd = dsHD[index];
            uitxtID.Text = hd.MaHD.ToString();
            

            uitxtTenCT.Text = db.CAUTHUs
                               .Where(ct => ct.MaCT == hd.MaCT)
                               .Select(ct => ct.TenCauThu)
                               .FirstOrDefault();
           
            uitxtCLB.Text = hd.CLBTruoc;
            uitxtBegin.Text = hd.NgayBatDau?.ToString("dd/MM/yyyy");
            uitxtUntil.Text = hd.NgayKetThuc?.ToString("dd/MM/yyyy");
            uitxtGiaTri.Text = hd.GiaTriChuyenNhuong.ToString();
            uitxtLuong.Text = hd.Luong.ToString();
            uitxtNote.Text = hd.GhiChu.ToString();


           

            var cauThu = db.CAUTHUs.FirstOrDefault(c => c.MaCT == maCTFilter);

           
        }

        private void uibtnThem_Click(object sender, EventArgs e)
        {
            uitxtTenCT.Enabled = true;
            DialogResult res = MessageBox.Show("Xác nhận thêm hợp đồng", "Thêm hợp đồng",
                                MessageBoxButtons.YesNo);
            if (res == DialogResult.Yes)
            {
                try
                {
                    bool exists = db.HOPDONGs.Any(h => h.MaCT == maCTFilter);
                    if (exists)
                    {
                        MessageBox.Show("Cầu thủ này đã có hợp đồng, không thể thêm nữa!");
                        return;
                    }
                    HOPDONG newHD = new HOPDONG
                    {
                        MaCT = maCTFilter,   // gán mã cầu thủ

                        CLBTruoc = uitxtCLB.Text,
                        NgayBatDau = DateTime.TryParse(uitxtBegin.Text, out DateTime bd) ? bd : (DateTime?)null,
                        NgayKetThuc = DateTime.TryParse(uitxtUntil.Text, out DateTime kt) ? kt : (DateTime?)null,
                        GiaTriChuyenNhuong = decimal.Parse(uitxtGiaTri.Text),
                        Luong = decimal.Parse(uitxtLuong.Text),
                        GhiChu = uitxtNote.Text
                    };
                    db.HOPDONGs.InsertOnSubmit(newHD);
                    db.SubmitChanges();

                    MessageBox.Show("Thêm hợp đồng thành công!");

                    // Load lại danh sách
                    dsHD = db.HOPDONGs.Where(h => h.MaCT == maCTFilter).ToList();
                    index = dsHD.Count - 1;

                    LoadData(); // ← sẽ load lại tên cầu thủ vào uitxtTenCT

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi thêm hợp đồng:" + ex.Message);

                }
            }
        }

        private void uibtnSua_Click(object sender, EventArgs e)
        {
            if (dsHD == null || dsHD.Count == 0) return;

            var hd = dsHD[index];

            DialogResult res = MessageBox.Show("Xác nhận sửa hợp đồng?", "Sửa hợp đồng", MessageBoxButtons.YesNo);
            if (res == DialogResult.Yes)
            {
                try
                {
                    // Cập nhật thông tin hợp đồng
                    hd.CLBTruoc = uitxtCLB.Text;

                    // Sửa hợp đồng
                    if (DateTime.TryParseExact(uitxtBegin.Text, "dd/MM/yyyy",
                            System.Globalization.CultureInfo.InvariantCulture,
                            System.Globalization.DateTimeStyles.None, out DateTime bd))
                    {
                        hd.NgayBatDau = bd;
                    }

                    if (DateTime.TryParseExact(uitxtUntil.Text, "dd/MM/yyyy",
                            System.Globalization.CultureInfo.InvariantCulture,
                            System.Globalization.DateTimeStyles.None, out DateTime kt))
                    {
                        hd.NgayKetThuc = kt;
                    }


                    hd.GiaTriChuyenNhuong = decimal.Parse(uitxtGiaTri.Text);
                    hd.Luong = decimal.Parse(uitxtLuong.Text);
                    hd.GhiChu = uitxtNote.Text;

                    db.SubmitChanges();

                    MessageBox.Show("Sửa hợp đồng thành công!");
                    LoadData(); // Load lại dữ liệu
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi sửa hợp đồng: " + ex.Message);
                }
            }
        }

        private void uibtnXoa_Click(object sender, EventArgs e)
        {
            if (dsHD == null || dsHD.Count == 0) return;

            var hd = dsHD[index];

            DialogResult res = MessageBox.Show("Xác nhận xóa hợp đồng này?", "Xóa hợp đồng", MessageBoxButtons.YesNo);
            if (res == DialogResult.Yes)
            {
                try
                {
                    db.HOPDONGs.DeleteOnSubmit(hd);
                    db.SubmitChanges();

                    MessageBox.Show("Xóa hợp đồng thành công!");

                    // Load lại danh sách hợp đồng
                    dsHD = db.HOPDONGs.Where(h => h.MaCT == maCTFilter).ToList();
                    index = 0; // reset về phần tử đầu tiên
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa hợp đồng: " + ex.Message);
                }
            }
        }

        private void uibtnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
   

      

    }
}
