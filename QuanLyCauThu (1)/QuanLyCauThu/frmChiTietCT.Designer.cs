using System.Windows.Forms;

namespace QuanLyCauThu
{
    partial class frmChiTietCT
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
            this.uiContextMenuStrip1 = new Sunny.UI.UIContextMenuStrip();
            this.uibtnThem = new Sunny.UI.UIButton();
            this.uibtnSua = new Sunny.UI.UIButton();
            this.uibtnXoa = new Sunny.UI.UIButton();
            this.uibtnThoat = new Sunny.UI.UIButton();
            this.uilblTenCT = new Sunny.UI.UILabel();
            this.uitxtTenCT = new Sunny.UI.UITextBox();
            this.uilblMaCT = new Sunny.UI.UILabel();
            this.uilblSoAo = new Sunny.UI.UILabel();
            this.uilblDateOfBirth = new Sunny.UI.UILabel();
            this.uilblQuocTich = new Sunny.UI.UILabel();
            this.uilblPos = new Sunny.UI.UILabel();
            this.uilblCaoNang = new Sunny.UI.UILabel();
            this.uitxtMaCT = new Sunny.UI.UITextBox();
            this.uitxtCaoNang = new Sunny.UI.UITextBox();
            this.uitxtDateOfBirth = new Sunny.UI.UITextBox();
            this.uitxtSoAo = new Sunny.UI.UITextBox();
            this.uitxtQuocTich = new Sunny.UI.UITextBox();
            this.uitxtPos = new Sunny.UI.UITextBox();
            this.uibtnXoaAnh = new Sunny.UI.UIButton();
            this.uibtnSuaAnh = new Sunny.UI.UIButton();
            this.picCauThu = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picCauThu)).BeginInit();
            this.SuspendLayout();
            // 
            // uiContextMenuStrip1
            // 
            this.uiContextMenuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.uiContextMenuStrip1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uiContextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.uiContextMenuStrip1.Name = "uiContextMenuStrip1";
            this.uiContextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // uibtnThem
            // 
            this.uibtnThem.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.uibtnThem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uibtnThem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uibtnThem.Location = new System.Drawing.Point(142, 472);
            this.uibtnThem.MinimumSize = new System.Drawing.Size(1, 1);
            this.uibtnThem.Name = "uibtnThem";
            this.uibtnThem.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.uibtnThem.RectSize = 2;
            this.uibtnThem.Size = new System.Drawing.Size(105, 31);
            this.uibtnThem.TabIndex = 17;
            this.uibtnThem.Text = "Thêm";
            this.uibtnThem.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.uibtnThem.Click += new System.EventHandler(this.uibtnThem_Click);
            // 
            // uibtnSua
            // 
            this.uibtnSua.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.uibtnSua.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uibtnSua.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uibtnSua.Location = new System.Drawing.Point(292, 472);
            this.uibtnSua.MinimumSize = new System.Drawing.Size(1, 1);
            this.uibtnSua.Name = "uibtnSua";
            this.uibtnSua.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.uibtnSua.RectSize = 2;
            this.uibtnSua.Size = new System.Drawing.Size(105, 31);
            this.uibtnSua.TabIndex = 18;
            this.uibtnSua.Text = "Sửa";
            this.uibtnSua.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.uibtnSua.Click += new System.EventHandler(this.uibtbSua_Click);
            // 
            // uibtnXoa
            // 
            this.uibtnXoa.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.uibtnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uibtnXoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uibtnXoa.Location = new System.Drawing.Point(448, 472);
            this.uibtnXoa.MinimumSize = new System.Drawing.Size(1, 1);
            this.uibtnXoa.Name = "uibtnXoa";
            this.uibtnXoa.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.uibtnXoa.RectSize = 2;
            this.uibtnXoa.Size = new System.Drawing.Size(105, 31);
            this.uibtnXoa.TabIndex = 19;
            this.uibtnXoa.Text = "Xóa";
            this.uibtnXoa.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.uibtnXoa.Click += new System.EventHandler(this.uibtnXoa_Click);
            // 
            // uibtnThoat
            // 
            this.uibtnThoat.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.uibtnThoat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uibtnThoat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uibtnThoat.Location = new System.Drawing.Point(602, 472);
            this.uibtnThoat.MinimumSize = new System.Drawing.Size(1, 1);
            this.uibtnThoat.Name = "uibtnThoat";
            this.uibtnThoat.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.uibtnThoat.RectSize = 2;
            this.uibtnThoat.Size = new System.Drawing.Size(105, 31);
            this.uibtnThoat.TabIndex = 20;
            this.uibtnThoat.Text = "Thoát";
            this.uibtnThoat.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.uibtnThoat.Click += new System.EventHandler(this.uibtnThoat_Click);
            // 
            // uilblTenCT
            // 
            this.uilblTenCT.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uilblTenCT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uilblTenCT.Location = new System.Drawing.Point(26, 83);
            this.uilblTenCT.Name = "uilblTenCT";
            this.uilblTenCT.Size = new System.Drawing.Size(68, 54);
            this.uilblTenCT.TabIndex = 0;
            this.uilblTenCT.Text = "Tên:";
            this.uilblTenCT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uitxtTenCT
            // 
            this.uitxtTenCT.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.uitxtTenCT.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uitxtTenCT.Location = new System.Drawing.Point(83, 98);
            this.uitxtTenCT.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uitxtTenCT.MinimumSize = new System.Drawing.Size(1, 16);
            this.uitxtTenCT.Name = "uitxtTenCT";
            this.uitxtTenCT.Padding = new System.Windows.Forms.Padding(5);
            this.uitxtTenCT.ShowText = false;
            this.uitxtTenCT.Size = new System.Drawing.Size(286, 29);
            this.uitxtTenCT.TabIndex = 12;
            this.uitxtTenCT.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.uitxtTenCT.Watermark = "";
            // 
            // uilblMaCT
            // 
            this.uilblMaCT.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uilblMaCT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uilblMaCT.Location = new System.Drawing.Point(26, 204);
            this.uilblMaCT.Name = "uilblMaCT";
            this.uilblMaCT.Size = new System.Drawing.Size(127, 23);
            this.uilblMaCT.TabIndex = 1;
            this.uilblMaCT.Text = "Mã cầu thủ:";
            this.uilblMaCT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uilblSoAo
            // 
            this.uilblSoAo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uilblSoAo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uilblSoAo.Location = new System.Drawing.Point(26, 410);
            this.uilblSoAo.Name = "uilblSoAo";
            this.uilblSoAo.Size = new System.Drawing.Size(75, 23);
            this.uilblSoAo.TabIndex = 2;
            this.uilblSoAo.Text = "Số áo:";
            this.uilblSoAo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uilblDateOfBirth
            // 
            this.uilblDateOfBirth.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uilblDateOfBirth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uilblDateOfBirth.Location = new System.Drawing.Point(26, 307);
            this.uilblDateOfBirth.Name = "uilblDateOfBirth";
            this.uilblDateOfBirth.Size = new System.Drawing.Size(106, 31);
            this.uilblDateOfBirth.TabIndex = 3;
            this.uilblDateOfBirth.Text = "Ngày sinh:";
            this.uilblDateOfBirth.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uilblQuocTich
            // 
            this.uilblQuocTich.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uilblQuocTich.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uilblQuocTich.Location = new System.Drawing.Point(352, 404);
            this.uilblQuocTich.Name = "uilblQuocTich";
            this.uilblQuocTich.Size = new System.Drawing.Size(109, 23);
            this.uilblQuocTich.TabIndex = 4;
            this.uilblQuocTich.Text = "Quốc tịch:";
            this.uilblQuocTich.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uilblPos
            // 
            this.uilblPos.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uilblPos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uilblPos.Location = new System.Drawing.Point(26, 360);
            this.uilblPos.Name = "uilblPos";
            this.uilblPos.Size = new System.Drawing.Size(78, 23);
            this.uilblPos.TabIndex = 5;
            this.uilblPos.Text = "Vị trí:";
            this.uilblPos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uilblCaoNang
            // 
            this.uilblCaoNang.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uilblCaoNang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uilblCaoNang.Location = new System.Drawing.Point(26, 258);
            this.uilblCaoNang.Name = "uilblCaoNang";
            this.uilblCaoNang.Size = new System.Drawing.Size(232, 29);
            this.uilblCaoNang.TabIndex = 6;
            this.uilblCaoNang.Text = "Chiều cao/ Cân nặng:";
            this.uilblCaoNang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uitxtMaCT
            // 
            this.uitxtMaCT.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.uitxtMaCT.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uitxtMaCT.Location = new System.Drawing.Point(160, 204);
            this.uitxtMaCT.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uitxtMaCT.MinimumSize = new System.Drawing.Size(1, 16);
            this.uitxtMaCT.Name = "uitxtMaCT";
            this.uitxtMaCT.Padding = new System.Windows.Forms.Padding(5);
            this.uitxtMaCT.ShowText = false;
            this.uitxtMaCT.Size = new System.Drawing.Size(64, 29);
            this.uitxtMaCT.TabIndex = 8;
            this.uitxtMaCT.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.uitxtMaCT.Watermark = "";
            // 
            // uitxtCaoNang
            // 
            this.uitxtCaoNang.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.uitxtCaoNang.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uitxtCaoNang.Location = new System.Drawing.Point(244, 258);
            this.uitxtCaoNang.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uitxtCaoNang.MinimumSize = new System.Drawing.Size(1, 16);
            this.uitxtCaoNang.Name = "uitxtCaoNang";
            this.uitxtCaoNang.Padding = new System.Windows.Forms.Padding(5);
            this.uitxtCaoNang.ShowText = false;
            this.uitxtCaoNang.Size = new System.Drawing.Size(150, 29);
            this.uitxtCaoNang.TabIndex = 9;
            this.uitxtCaoNang.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.uitxtCaoNang.Watermark = "";
            // 
            // uitxtDateOfBirth
            // 
            this.uitxtDateOfBirth.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.uitxtDateOfBirth.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uitxtDateOfBirth.Location = new System.Drawing.Point(139, 309);
            this.uitxtDateOfBirth.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uitxtDateOfBirth.MinimumSize = new System.Drawing.Size(1, 16);
            this.uitxtDateOfBirth.Name = "uitxtDateOfBirth";
            this.uitxtDateOfBirth.Padding = new System.Windows.Forms.Padding(5);
            this.uitxtDateOfBirth.ShowText = false;
            this.uitxtDateOfBirth.Size = new System.Drawing.Size(150, 29);
            this.uitxtDateOfBirth.TabIndex = 10;
            this.uitxtDateOfBirth.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.uitxtDateOfBirth.Watermark = "";
            // 
            // uitxtSoAo
            // 
            this.uitxtSoAo.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.uitxtSoAo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uitxtSoAo.Location = new System.Drawing.Point(131, 404);
            this.uitxtSoAo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uitxtSoAo.MinimumSize = new System.Drawing.Size(1, 16);
            this.uitxtSoAo.Name = "uitxtSoAo";
            this.uitxtSoAo.Padding = new System.Windows.Forms.Padding(5);
            this.uitxtSoAo.ShowText = false;
            this.uitxtSoAo.Size = new System.Drawing.Size(78, 29);
            this.uitxtSoAo.TabIndex = 11;
            this.uitxtSoAo.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.uitxtSoAo.Watermark = "";
            // 
            // uitxtQuocTich
            // 
            this.uitxtQuocTich.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.uitxtQuocTich.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uitxtQuocTich.Location = new System.Drawing.Point(468, 404);
            this.uitxtQuocTich.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uitxtQuocTich.MinimumSize = new System.Drawing.Size(1, 16);
            this.uitxtQuocTich.Name = "uitxtQuocTich";
            this.uitxtQuocTich.Padding = new System.Windows.Forms.Padding(5);
            this.uitxtQuocTich.ShowText = false;
            this.uitxtQuocTich.Size = new System.Drawing.Size(150, 29);
            this.uitxtQuocTich.TabIndex = 9;
            this.uitxtQuocTich.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.uitxtQuocTich.Watermark = "";
            // 
            // uitxtPos
            // 
            this.uitxtPos.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.uitxtPos.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uitxtPos.Location = new System.Drawing.Point(131, 360);
            this.uitxtPos.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uitxtPos.MinimumSize = new System.Drawing.Size(1, 16);
            this.uitxtPos.Name = "uitxtPos";
            this.uitxtPos.Padding = new System.Windows.Forms.Padding(5);
            this.uitxtPos.ShowText = false;
            this.uitxtPos.Size = new System.Drawing.Size(78, 29);
            this.uitxtPos.TabIndex = 9;
            this.uitxtPos.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.uitxtPos.Watermark = "";
            // 
            // uibtnXoaAnh
            // 
            this.uibtnXoaAnh.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.uibtnXoaAnh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uibtnXoaAnh.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uibtnXoaAnh.Location = new System.Drawing.Point(737, 332);
            this.uibtnXoaAnh.MinimumSize = new System.Drawing.Size(1, 1);
            this.uibtnXoaAnh.Name = "uibtnXoaAnh";
            this.uibtnXoaAnh.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.uibtnXoaAnh.RectSize = 2;
            this.uibtnXoaAnh.Size = new System.Drawing.Size(105, 31);
            this.uibtnXoaAnh.TabIndex = 22;
            this.uibtnXoaAnh.Text = "Xóa ảnh";
            this.uibtnXoaAnh.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.uibtnXoaAnh.Click += new System.EventHandler(this.uibtnXoaAnh_Click);
            // 
            // uibtnSuaAnh
            // 
            this.uibtnSuaAnh.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.uibtnSuaAnh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uibtnSuaAnh.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uibtnSuaAnh.Location = new System.Drawing.Point(548, 332);
            this.uibtnSuaAnh.MinimumSize = new System.Drawing.Size(1, 1);
            this.uibtnSuaAnh.Name = "uibtnSuaAnh";
            this.uibtnSuaAnh.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.uibtnSuaAnh.RectSize = 2;
            this.uibtnSuaAnh.Size = new System.Drawing.Size(105, 31);
            this.uibtnSuaAnh.TabIndex = 23;
            this.uibtnSuaAnh.Text = "Sửa ảnh";
            this.uibtnSuaAnh.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.uibtnSuaAnh.Click += new System.EventHandler(this.uibtnThemAnh_Click);
            // 
            // picCauThu
            // 
            this.picCauThu.Location = new System.Drawing.Point(545, 35);
            this.picCauThu.Name = "picCauThu";
            this.picCauThu.Size = new System.Drawing.Size(294, 285);
            this.picCauThu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picCauThu.TabIndex = 21;
            this.picCauThu.TabStop = false;
            this.picCauThu.Click += new System.EventHandler(this.picCauThu_Click);
            // 
            // frmChiTietCT
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(852, 551);
            this.ControlBox = false;
            this.Controls.Add(this.uibtnSuaAnh);
            this.Controls.Add(this.uibtnXoaAnh);
            this.Controls.Add(this.uitxtMaCT);
            this.Controls.Add(this.uitxtCaoNang);
            this.Controls.Add(this.uitxtDateOfBirth);
            this.Controls.Add(this.uitxtSoAo);
            this.Controls.Add(this.uitxtQuocTich);
            this.Controls.Add(this.uitxtPos);
            this.Controls.Add(this.uilblPos);
            this.Controls.Add(this.picCauThu);
            this.Controls.Add(this.uilblQuocTich);
            this.Controls.Add(this.uilblCaoNang);
            this.Controls.Add(this.uitxtTenCT);
            this.Controls.Add(this.uilblSoAo);
            this.Controls.Add(this.uilblDateOfBirth);
            this.Controls.Add(this.uibtnThoat);
            this.Controls.Add(this.uibtnXoa);
            this.Controls.Add(this.uibtnSua);
            this.Controls.Add(this.uilblMaCT);
            this.Controls.Add(this.uibtnThem);
            this.Controls.Add(this.uilblTenCT);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmChiTietCT";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Chi tiết cầu thủ";
            this.ZoomScaleRect = new System.Drawing.Rectangle(19, 19, 846, 539);
            this.Load += new System.EventHandler(this.frmChiTietCT_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picCauThu)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private Sunny.UI.UIContextMenuStrip uiContextMenuStrip1;
        private Sunny.UI.UIButton uibtnThem;
        private Sunny.UI.UIButton uibtnSua;
        private Sunny.UI.UIButton uibtnXoa;
        private Sunny.UI.UIButton uibtnThoat;
        private Sunny.UI.UILabel uilblTenCT;
        private Sunny.UI.UITextBox uitxtTenCT;
        private Sunny.UI.UILabel uilblMaCT;
        private Sunny.UI.UILabel uilblSoAo;
        private Sunny.UI.UILabel uilblDateOfBirth;
        private Sunny.UI.UILabel uilblQuocTich;
        private Sunny.UI.UILabel uilblPos;
        private Sunny.UI.UILabel uilblCaoNang;
        private PictureBox picCauThu;
        private Sunny.UI.UITextBox uitxtMaCT;
        private Sunny.UI.UITextBox uitxtCaoNang;
        private Sunny.UI.UITextBox uitxtDateOfBirth;
        private Sunny.UI.UITextBox uitxtSoAo;
        private Sunny.UI.UITextBox uitxtQuocTich;
        private Sunny.UI.UITextBox uitxtPos;
        private Sunny.UI.UIButton uibtnXoaAnh;
        private Sunny.UI.UIButton uibtnSuaAnh;
    }
}