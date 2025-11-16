using Sunny.UI;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCauThu.Forms
{
    partial class chfrmCauThu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.uiDataGridView1 = new Sunny.UI.UIDataGridView();
            this.uibtnHopDong = new Sunny.UI.UIButton();
            this.uiPanel2 = new Sunny.UI.UIPanel();
            this.uibtnThongKe = new Sunny.UI.UIButton();
            this.uiPanel1 = new Sunny.UI.UIPanel();
            this.uigbSearch = new Sunny.UI.UIGroupBox();
            this.uibtnSearch = new Sunny.UI.UIButton();
            this.uicboPos = new Sunny.UI.UIComboBox();
            this.uicboNation = new Sunny.UI.UIComboBox();
            this.uitxtSearch = new Sunny.UI.UITextBox();
            this.uibtnChiTiet = new Sunny.UI.UIButton();
            this.uibuttonPrint = new Sunny.UI.UISymbolButton();
            ((System.ComponentModel.ISupportInitialize)(this.uiDataGridView1)).BeginInit();
            this.uiPanel2.SuspendLayout();
            this.uiPanel1.SuspendLayout();
            this.uigbSearch.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiDataGridView1
            // 
            this.uiDataGridView1.AllowUserToAddRows = false;
            this.uiDataGridView1.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.uiDataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.uiDataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.uiDataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.uiDataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            this.uiDataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.uiDataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.uiDataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.uiDataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.uiDataGridView1.DefaultCellStyle = dataGridViewCellStyle3;
            this.uiDataGridView1.EnableHeadersVisualStyles = false;
            this.uiDataGridView1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uiDataGridView1.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this.uiDataGridView1.Location = new System.Drawing.Point(0, 0);
            this.uiDataGridView1.Name = "uiDataGridView1";
            this.uiDataGridView1.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.uiDataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.uiDataGridView1.RowHeadersWidth = 51;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uiDataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this.uiDataGridView1.RowTemplate.Height = 24;
            this.uiDataGridView1.SelectedIndex = -1;
            this.uiDataGridView1.Size = new System.Drawing.Size(800, 262);
            this.uiDataGridView1.StripeOddColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.uiDataGridView1.TabIndex = 13;
            this.uiDataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.uiDataGridView1_CellContentClick);
            // 
            // uibtnHopDong
            // 
            this.uibtnHopDong.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.uibtnHopDong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uibtnHopDong.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uibtnHopDong.Location = new System.Drawing.Point(535, 395);
            this.uibtnHopDong.MinimumSize = new System.Drawing.Size(1, 1);
            this.uibtnHopDong.Name = "uibtnHopDong";
            this.uibtnHopDong.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.uibtnHopDong.RectSize = 2;
            this.uibtnHopDong.Size = new System.Drawing.Size(105, 31);
            this.uibtnHopDong.TabIndex = 18;
            this.uibtnHopDong.Text = "Hợp đồng";
            this.uibtnHopDong.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.uibtnHopDong.Click += new System.EventHandler(this.uibtnHopDong_Click);
            // 
            // uiPanel2
            // 
            this.uiPanel2.Controls.Add(this.uiDataGridView1);
            this.uiPanel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.uiPanel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uiPanel2.Location = new System.Drawing.Point(0, 125);
            this.uiPanel2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiPanel2.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiPanel2.Name = "uiPanel2";
            this.uiPanel2.RectColor = System.Drawing.Color.White;
            this.uiPanel2.Size = new System.Drawing.Size(800, 262);
            this.uiPanel2.TabIndex = 20;
            this.uiPanel2.Text = "uiPanel2";
            this.uiPanel2.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uibtnThongKe
            // 
            this.uibtnThongKe.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.uibtnThongKe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uibtnThongKe.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uibtnThongKe.Location = new System.Drawing.Point(314, 395);
            this.uibtnThongKe.MinimumSize = new System.Drawing.Size(1, 1);
            this.uibtnThongKe.Name = "uibtnThongKe";
            this.uibtnThongKe.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.uibtnThongKe.RectSize = 2;
            this.uibtnThongKe.Size = new System.Drawing.Size(105, 31);
            this.uibtnThongKe.TabIndex = 17;
            this.uibtnThongKe.Text = "Thống Kê";
            this.uibtnThongKe.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.uibtnThongKe.Click += new System.EventHandler(this.uibtnThongKe_Click);
            // 
            // uiPanel1
            // 
            this.uiPanel1.Controls.Add(this.uigbSearch);
            this.uiPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.uiPanel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uiPanel1.Location = new System.Drawing.Point(0, 35);
            this.uiPanel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiPanel1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiPanel1.Name = "uiPanel1";
            this.uiPanel1.RectColor = System.Drawing.Color.White;
            this.uiPanel1.Size = new System.Drawing.Size(800, 90);
            this.uiPanel1.TabIndex = 19;
            this.uiPanel1.Text = null;
            this.uiPanel1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.uiPanel1.Click += new System.EventHandler(this.uiPanel1_Click);
            // 
            // uigbSearch
            // 
            this.uigbSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.uigbSearch.Controls.Add(this.uibtnSearch);
            this.uigbSearch.Controls.Add(this.uicboPos);
            this.uigbSearch.Controls.Add(this.uicboNation);
            this.uigbSearch.Controls.Add(this.uitxtSearch);
            this.uigbSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uigbSearch.Location = new System.Drawing.Point(13, 5);
            this.uigbSearch.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uigbSearch.MinimumSize = new System.Drawing.Size(1, 1);
            this.uigbSearch.Name = "uigbSearch";
            this.uigbSearch.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.uigbSearch.Size = new System.Drawing.Size(764, 75);
            this.uigbSearch.TabIndex = 22;
            this.uigbSearch.Text = "Tìm kiếm";
            this.uigbSearch.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uibtnSearch
            // 
            this.uibtnSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.uibtnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uibtnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uibtnSearch.Location = new System.Drawing.Point(645, 33);
            this.uibtnSearch.MinimumSize = new System.Drawing.Size(1, 1);
            this.uibtnSearch.Name = "uibtnSearch";
            this.uibtnSearch.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.uibtnSearch.RectSize = 2;
            this.uibtnSearch.Size = new System.Drawing.Size(105, 31);
            this.uibtnSearch.TabIndex = 17;
            this.uibtnSearch.Text = "Tìm";
            this.uibtnSearch.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.uibtnSearch.Click += new System.EventHandler(this.uibtnSearch_Click);
            // 
            // uicboPos
            // 
            this.uicboPos.AutoSize = true;
            this.uicboPos.DataSource = null;
            this.uicboPos.DropDownStyle = Sunny.UI.UIDropDownStyle.DropDownList;
            this.uicboPos.FillColor = System.Drawing.Color.White;
            this.uicboPos.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uicboPos.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.uicboPos.Items.AddRange(new object[] {
            "GK",
            "CB",
            "LB",
            "RB",
            "CDM",
            "LM",
            "RM",
            "CM",
            "CAM",
            "LW",
            "RW",
            "CF",
            "ST"});
            this.uicboPos.ItemSelectForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.uicboPos.Location = new System.Drawing.Point(64, 33);
            this.uicboPos.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uicboPos.MinimumSize = new System.Drawing.Size(63, 0);
            this.uicboPos.Name = "uicboPos";
            this.uicboPos.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this.uicboPos.Size = new System.Drawing.Size(133, 34);
            this.uicboPos.SymbolSize = 24;
            this.uicboPos.TabIndex = 1;
            this.uicboPos.Text = "Vị trí";
            this.uicboPos.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.uicboPos.Watermark = "";
            // 
            // uicboNation
            // 
            this.uicboNation.AutoSize = true;
            this.uicboNation.DataSource = null;
            this.uicboNation.DropDownStyle = Sunny.UI.UIDropDownStyle.DropDownList;
            this.uicboNation.FillColor = System.Drawing.Color.White;
            this.uicboNation.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uicboNation.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.uicboNation.Items.AddRange(new object[] {
            "Argentina",
            "Brazil",
            "France",
            "Germany",
            "Italy",
            "Spain",
            "England",
            "Portugal",
            "Netherlands",
            "Belgium",
            "Croatia",
            "Uruguay",
            "Sweden",
            "Switzerland",
            "Denmark",
            "Norway",
            "Poland",
            "Serbia",
            "Turkey",
            "Mexico",
            "United States",
            "Japan",
            "South Korea",
            "Australia",
            "Morocco",
            "Senegal",
            "Nigeria",
            "Cameroon",
            "Egypt",
            "Chile",
            "Colombia"});
            this.uicboNation.ItemSelectForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.uicboNation.Location = new System.Drawing.Point(205, 33);
            this.uicboNation.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uicboNation.MinimumSize = new System.Drawing.Size(63, 0);
            this.uicboNation.Name = "uicboNation";
            this.uicboNation.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this.uicboNation.Size = new System.Drawing.Size(133, 34);
            this.uicboNation.SymbolSize = 24;
            this.uicboNation.TabIndex = 2;
            this.uicboNation.Text = "Quốc tịch";
            this.uicboNation.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.uicboNation.Watermark = "";
            // 
            // uitxtSearch
            // 
            this.uitxtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.uitxtSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.uitxtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uitxtSearch.Location = new System.Drawing.Point(395, 33);
            this.uitxtSearch.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uitxtSearch.MinimumSize = new System.Drawing.Size(1, 16);
            this.uitxtSearch.Name = "uitxtSearch";
            this.uitxtSearch.Padding = new System.Windows.Forms.Padding(5);
            this.uitxtSearch.ShowText = false;
            this.uitxtSearch.Size = new System.Drawing.Size(232, 29);
            this.uitxtSearch.TabIndex = 21;
            this.uitxtSearch.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.uitxtSearch.Watermark = "";
            // 
            // uibtnChiTiet
            // 
            this.uibtnChiTiet.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.uibtnChiTiet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uibtnChiTiet.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uibtnChiTiet.Location = new System.Drawing.Point(105, 395);
            this.uibtnChiTiet.MinimumSize = new System.Drawing.Size(1, 1);
            this.uibtnChiTiet.Name = "uibtnChiTiet";
            this.uibtnChiTiet.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.uibtnChiTiet.RectSize = 2;
            this.uibtnChiTiet.Size = new System.Drawing.Size(105, 31);
            this.uibtnChiTiet.TabIndex = 16;
            this.uibtnChiTiet.Text = "Chi Tiết";
            this.uibtnChiTiet.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.uibtnChiTiet.Click += new System.EventHandler(this.uibtnChiTiet_Click);
            // 
            // uibuttonPrint
            // 
            this.uibuttonPrint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.uibuttonPrint.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uibuttonPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uibuttonPrint.Location = new System.Drawing.Point(766, 393);
            this.uibuttonPrint.MinimumSize = new System.Drawing.Size(1, 1);
            this.uibuttonPrint.Name = "uibuttonPrint";
            this.uibuttonPrint.Size = new System.Drawing.Size(31, 29);
            this.uibuttonPrint.Symbol = 61639;
            this.uibuttonPrint.TabIndex = 21;
            this.uibuttonPrint.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.uibuttonPrint.Click += new System.EventHandler(this.uiSymbolButton1_Click);
            // 
            // chfrmCauThu
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.ControlBox = false;
            this.Controls.Add(this.uibuttonPrint);
            this.Controls.Add(this.uibtnHopDong);
            this.Controls.Add(this.uiPanel2);
            this.Controls.Add(this.uibtnThongKe);
            this.Controls.Add(this.uiPanel1);
            this.Controls.Add(this.uibtnChiTiet);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Movable = false;
            this.Name = "chfrmCauThu";
            this.Text = "Cầu Thủ";
            this.ZoomScaleRect = new System.Drawing.Rectangle(19, 19, 800, 450);
            this.Load += new System.EventHandler(this.FormCauThu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.uiDataGridView1)).EndInit();
            this.uiPanel2.ResumeLayout(false);
            this.uiPanel1.ResumeLayout(false);
            this.uigbSearch.ResumeLayout(false);
            this.uigbSearch.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Sunny.UI.UIDataGridView uiDataGridView1;
        private Sunny.UI.UIButton uibtnHopDong;
        private Sunny.UI.UIPanel uiPanel2;
        private Sunny.UI.UIButton uibtnThongKe;
        private Sunny.UI.UIPanel uiPanel1;
        private Sunny.UI.UIButton uibtnChiTiet;
        private Sunny.UI.UIComboBox uicboPos;
        private Sunny.UI.UIComboBox uicboNation;
        private UIButton uibtnSearch;
        private UITextBox uitxtSearch;
        private UIGroupBox uigbSearch;
        private UISymbolButton uibuttonPrint;
    }
}