namespace QuanLyCauThu
{
    partial class frmChiTietThanhVien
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
            this.picThanhVien = new System.Windows.Forms.PictureBox();
            this.uibtnThoat = new Sunny.UI.UIButton();
            ((System.ComponentModel.ISupportInitialize)(this.picThanhVien)).BeginInit();
            this.SuspendLayout();
            // 
            // picThanhVien
            // 
            this.picThanhVien.Location = new System.Drawing.Point(211, 35);
            this.picThanhVien.Name = "picThanhVien";
            this.picThanhVien.Size = new System.Drawing.Size(460, 449);
            this.picThanhVien.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picThanhVien.TabIndex = 0;
            this.picThanhVien.TabStop = false;
            // 
            // uibtnThoat
            // 
            this.uibtnThoat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uibtnThoat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uibtnThoat.Location = new System.Drawing.Point(394, 510);
            this.uibtnThoat.MinimumSize = new System.Drawing.Size(1, 1);
            this.uibtnThoat.Name = "uibtnThoat";
            this.uibtnThoat.Size = new System.Drawing.Size(100, 35);
            this.uibtnThoat.TabIndex = 1;
            this.uibtnThoat.Text = "Thoát";
            this.uibtnThoat.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.uibtnThoat.Click += new System.EventHandler(this.uibtnThoat_Click);
            // 
            // frmChiTietThanhVien
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(880, 548);
            this.ControlBox = false;
            this.Controls.Add(this.uibtnThoat);
            this.Controls.Add(this.picThanhVien);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmChiTietThanhVien";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Chi tiết thành viên";
            this.ZoomScaleRect = new System.Drawing.Rectangle(19, 19, 800, 450);
            this.Load += new System.EventHandler(this.frmChiTietThanhVien_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picThanhVien)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox picThanhVien;
        private Sunny.UI.UIButton uibtnThoat;
    }
}