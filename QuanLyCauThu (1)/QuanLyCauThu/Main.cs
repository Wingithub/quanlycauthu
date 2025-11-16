using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sunny.UI;

namespace QuanLyCauThu
{
    public partial class Main : UIForm
    {
        //fields 
        private Control currentButton;
        private Random random;
        private int tempIndex;
        private Form activeForm;
        private Timer colorTimer;
        private int tempColorIndex = -1;

        //constructor
        public Main()
        {
            InitializeComponent();
            random = new Random();
            uisymbtnTrangChu.Visible = true;
            
            uisymbtnTrangChu.Click += uisymbtnTrangChu_Click;
            uisymbtnCauThu.Click += uisymbtnCauThu_Click;
            uisymbtnLichTap.Click += uisymbtnLichTap_Click;
            uisymbtnNhanVien.Click += uisymbtnNhanVien_Click;
            this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
        }
        [DllImport("user32.Dll", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.Dll", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        private void Main_Load(object sender, EventArgs e)
        {
            StartColorTimer();
        }
       
        private Color SelectThemeColor()
        {
            int index = random.Next(ThemeColor.colorList.Count);
            while (tempIndex == index)
            {
                index = random.Next(ThemeColor.colorList.Count);
            }
            tempIndex = index;
            string color = ThemeColor.colorList[index];
            return ColorTranslator.FromHtml(color);
        }

        private Color SelectRandomColorForLabel()
        {
            int index = random.Next(ThemeColor.colorList.Count);
            while (tempColorIndex == index)
            {
                index = random.Next(ThemeColor.colorList.Count);
            }
            tempColorIndex = index;
            string color = ThemeColor.colorList[index];
            return ColorTranslator.FromHtml(color);
        }

        private void ActivateButton(object btnSender)
        {
            if (btnSender != null)
            {
                Control btn = (Control)btnSender;
                if (currentButton != btn)
                {
                    DisableUIButton();
                    Color color = SelectThemeColor();
                    currentButton = btn;
                    if (btn is Sunny.UI.UISymbolButton symbolBtn)
                    {
                        symbolBtn.BackColor = color;
                        symbolBtn.ForeColor = Color.White;
                        symbolBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                        symbolBtn.RectColor = color;
                        symbolBtn.FillColor = color;
                    }
                    else
                    {
                        currentButton.BackColor = color;
                        currentButton.ForeColor = Color.White;
                        currentButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    }
                    uiPanelTitleBar.FillColor = color;
                    uiPanelLogo.FillColor = ThemeColor.ChangeColorBrightness(color, -0.3);
                    ThemeColor.PrimaryColor = color;
                    ThemeColor.SecondaryColor = ThemeColor.ChangeColorBrightness(color, -0.3);
                    uisymbtnTrangChu.Visible = true;
                }
            }
        }

        private void DisableUIButton()
        {
            foreach (Control previousBtn in uiPanelMenu.Controls)
            {
                if (previousBtn is Sunny.UI.UISymbolButton symbolBtn)
                {
                    symbolBtn.BackColor = Color.FromArgb(51, 51, 76);
                    symbolBtn.ForeColor = Color.Gainsboro;
                    symbolBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    symbolBtn.RectColor = Color.FromArgb(51, 51, 76);
                    symbolBtn.FillColor = Color.FromArgb(51, 51, 76);
                }
            }
        }

        private void OpenChildForm(Form childForm, object btnSender)
        {
            if (activeForm != null)
            {
                activeForm.Close();
            }
            ActivateButton(btnSender);
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            this.uiPanel1.Controls.Add(childForm);
            this.uiPanel1.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
            lblTitle.Text = childForm.Text;
        }

  
        private void StartColorTimer()
        {
            colorTimer = new Timer();
            colorTimer.Interval = 1000;  // Đổi màu mỗi 2 giây
            colorTimer.Tick += ColorTimer_Tick;
            colorTimer.Start();
        }

        private void ColorTimer_Tick(object sender, EventArgs e)
        {
            // Đổi màu lblLogo (REAL MADRID)
            if (lblLogo != null)
            {
                lblLogo.ForeColor = SelectRandomColorForLabel();
            }
        }

        private void panelDeskop_Paint(object sender, PaintEventArgs e)
        {
        }

        private void uisymbtnTrangChu_Click(object sender, EventArgs e)
        {
            if (activeForm != null)
            {
                activeForm.Close();
                Reset();
            }
        }

        private void uisymbtnCauThu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Forms.chfrmCauThu(), sender);
        }

        private void uisymbtnNhanVien_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Forms.chfrmNhanVien(), sender);
        }

        private void uisymbtnLichTap_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Forms.chfrmLichTap(), sender);
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
        }

        // Dừng Timer khi đóng form
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (colorTimer != null)
            {
                colorTimer.Stop();
                colorTimer.Dispose();
            }
            base.OnFormClosing(e);
        }

        private void uiPanelMenu_Click(object sender, EventArgs e)
        {

        }

        private void uiImageButton1_Click(object sender, EventArgs e)
        {

        }
        private void Reset()
        {
            DisableUIButton();
            lblTitle.Text = "Quản Lí Cầu Thủ";
            uiPanelTitleBar.FillColor = Color.FromArgb(0, 150, 136);
            uiPanelLogo.FillColor = Color.FromArgb(39, 39, 58);
            currentButton = null;
            uisymbtnTrangChu.Visible = true;

        }

        private void uiPanelTitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void uibtnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn đăng xuất không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                this.Close(); // đóng hẳn form hiện tại
                frmDangNhap dangnhap = new frmDangNhap();
                dangnhap.Show();
            }
        }
     
        private void uiLabel2_Click(object sender, EventArgs e)
        {
 
        }

        private void uiSymbolThanhVien_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Forms.chfrmThanhVien(), sender);
        }

        private void uibuttonExit_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("Bạn có muốn thoát không ?", "Exit",
                                                MessageBoxButtons.YesNo);
            if (res == DialogResult.Yes) 
            {
                this.Close();
            }
        }
    }
}