    using System;

    using System.Data;
    using System.Drawing;
    using System.Linq;
    using Sunny.UI;


    using System.Windows.Forms;

    namespace QuanLyCauThu.Forms
    {
        public partial class chfrmCauThu : UIForm
        {
            QuanLyCauThuDataContext db = new QuanLyCauThuDataContext();

            public chfrmCauThu()
            {
                InitializeComponent();
            
            }
            private void FormCauThu_Load(object sender, EventArgs e)
            {
                LoadTheme();
                LoadData();
                // Đặt option "tất cả" ở đầu danh sách
                LoadComboBox();
            
            }
            private void LoadTheme()
            {
                foreach (Control control in this.Controls)
                {
                    if (control is Sunny.UI.UIButton uiBtn)
                    {
                        uiBtn.BackColor = ThemeColor.PrimaryColor;
                        uiBtn.ForeColor = Color.White;
                        uiBtn.FillColor = ThemeColor.PrimaryColor;
                        uiBtn.RectColor = ThemeColor.SecondaryColor;
                        uiBtn.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular);
                    }

                    else if (control.GetType() == typeof(Button))
                    {
                        control.Enabled = false;
                        Button btn = (Button)control;
                        btn.BackColor = ThemeColor.PrimaryColor;
                        btn.ForeColor = Color.White;
                        btn.FlatAppearance.BorderColor = ThemeColor.SecondaryColor;
                    }
                }

            }
     
            private void LoadData()
            {

                uiDataGridView1.DataSource = (
                from d in db.CAUTHUs
                select new
                {
                    d.MaCT,
                    d.TenCauThu,
                    d.ChieuCao_CanNang,
                    d.SoAo,
                    d.ViTri,
                    d.QuocTich
                }

             );
                uiDataGridView1.Columns["MaCT"].Visible = false; // ẩn cột mã
                uiDataGridView1.Columns[1].HeaderText = "Tên Cầu Thủ";
                uiDataGridView1.Columns[2].HeaderText = "Chiều cao / Cân nặng";
                uiDataGridView1.Columns[3].HeaderText = "Số áo";
                uiDataGridView1.Columns[4].HeaderText = "Vị trí";
                uiDataGridView1.Columns[5].HeaderText = "Quốc tịch";

            }
        
            private void FilterData(object sender, EventArgs e)
            {
                string pos = uicboPos.Text.Trim();
                string nation = uicboNation.Text.Trim();
                string name = uitxtSearch.Text.Trim();
          
                var query = from d in db.CAUTHUs
                            select new
                            {
                                d.MaCT,
                                d.TenCauThu,
                                d.ChieuCao_CanNang,
                                d.SoAo,
                                d.ViTri,
                                d.NgaySinh,
                                d.QuocTich
                            };

                if (!string.IsNullOrEmpty(pos) && pos != "Vị trí")
                    query = query.Where(x => x.ViTri == pos);

                if (!string.IsNullOrEmpty(nation) && nation != "Quốc tịch")
                    query = query.Where(x => x.QuocTich == nation);
                if (!string.IsNullOrEmpty(name))
                    query = query.Where(x => x.TenCauThu.Contains(name));

                uiDataGridView1.DataSource = query.ToList();
                uiDataGridView1.Columns["MaCT"].Visible = false; // ẩn cột nhưng vẫn có trong data
                uiDataGridView1.Columns[1].HeaderText = "Tên Cầu Thủ";
                uiDataGridView1.Columns[2].HeaderText = "Chiều cao / Cân nặng";
                uiDataGridView1.Columns[3].HeaderText = "Số áo";
                uiDataGridView1.Columns[4].HeaderText = "Vị trí";
           
                uiDataGridView1.Columns[5].HeaderText = "Quốc tịch";
            }
            private void LoadComboBox()
            {
                uicboPos.Items.Insert(0, "Vị trí");
                uicboPos.SelectedIndex = 0;
                uicboPos.SelectedIndexChanged += FilterData;

                // Quốc tịch: lấy danh sách duy nhất từ DB và sắp xếp
                var nations = db.CAUTHUs
                                .Select(c => c.QuocTich)
                                .Distinct()
                                .OrderBy(q => q)   // sắp xếp theo bảng chữ cái
                                .ToList();

                uicboNation.Items.Clear();
                uicboNation.Items.Add("Quốc tịch"); // mặc định "tất cả"
                foreach (var nation in nations)
                {
                    uicboNation.Items.Add(nation);
                }
                uicboNation.SelectedIndex = 0;
                uicboNation.SelectedIndexChanged += FilterData;
            }

       
            private void uibtnSearch_Click(object sender, EventArgs e) // tìm theo tên
            {
                FilterData(sender, e);
            }
            private void uiPanel1_Click(object sender, EventArgs e)
            {

            }

            private void uibtnChiTiet_Click(object sender, EventArgs e)
            {
                if (uiDataGridView1.CurrentRow != null)
                {
                    int maCT = Convert.ToInt32(uiDataGridView1.CurrentRow.Cells["MaCT"].Value);
                    frmChiTietCT chitietcauthu = new frmChiTietCT(maCT);
                    chitietcauthu.ShowDialog(); // Mở form chi tiết dạng popup
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn cầu thủ trong danh sách!", "Thông báo");
                }
                LoadData();
            }

            private void uiDataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
            {

            }

            private void uibtnHopDong_Click(object sender, EventArgs e)
            {
                if (uiDataGridView1.CurrentRow != null)
                {
                    int maCT = Convert.ToInt32(uiDataGridView1.CurrentRow.Cells["MaCT"].Value);
                    frmHopDongCT hopDong = new frmHopDongCT(maCT); // truyền MaCT
                    hopDong.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn cầu thủ trong danh sách!", "Thông báo");
                }
            }

        private void uibtnThongKe_Click(object sender, EventArgs e)
        {
            if (uiDataGridView1.CurrentRow != null)
            {
                int maCT = Convert.ToInt32(uiDataGridView1.CurrentRow.Cells["MaCT"].Value);
                frmThongKeCT tk = new frmThongKeCT(maCT); // truyền MaCT
                tk.ShowDialog();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn cầu thủ trong danh sách!", "Thông báo");
            }
        }

        private void uiSymbolButton1_Click(object sender, EventArgs e)
        {
            frmCauThuPrinter f = new frmCauThuPrinter();
            f.ShowDialog();
        }
    }
    }
