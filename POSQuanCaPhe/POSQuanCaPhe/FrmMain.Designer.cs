namespace POSQuanCaPhe
{
    partial class FrmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlMenu = new Panel();
            btnBanHang = new Button();
            btnThucDon = new Button();
            btnKhachHang = new Button();
            lblLogo = new Label();
            btnDangXuat = new Button();
            btnNhanVien = new Button();
            btnBaoCao = new Button();
            pnlTop = new Panel();
            lblAdmin = new Label();
            lblTieuDe = new Label();
            pnlContent = new Panel();
            button1 = new Button();
            pnlMenu.SuspendLayout();
            pnlTop.SuspendLayout();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(75, 48, 37);
            pnlMenu.Controls.Add(btnBanHang);
            pnlMenu.Controls.Add(btnThucDon);
            pnlMenu.Controls.Add(btnKhachHang);
            pnlMenu.Controls.Add(lblLogo);
            pnlMenu.Controls.Add(btnDangXuat);
            pnlMenu.Controls.Add(btnNhanVien);
            pnlMenu.Controls.Add(btnBaoCao);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(208, 528);
            pnlMenu.TabIndex = 0;
            // 
            // btnBanHang
            // 
            btnBanHang.BackColor = Color.FromArgb(75, 48, 37);
            btnBanHang.Cursor = Cursors.Hand;
            btnBanHang.FlatAppearance.BorderColor = Color.FromArgb(76, 46, 35);
            btnBanHang.FlatAppearance.BorderSize = 0;
            btnBanHang.FlatAppearance.MouseDownBackColor = Color.FromArgb(90, 55, 42);
            btnBanHang.FlatAppearance.MouseOverBackColor = Color.FromArgb(110, 70, 55);
            btnBanHang.FlatStyle = FlatStyle.Flat;
            btnBanHang.Font = new Font("Georgia", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBanHang.ForeColor = Color.White;
            btnBanHang.Location = new Point(0, 98);
            btnBanHang.Name = "btnBanHang";
            btnBanHang.Padding = new Padding(20, 0, 0, 0);
            btnBanHang.Size = new Size(208, 49);
            btnBanHang.TabIndex = 0;
            btnBanHang.Text = "\t\U0001f6d2  Bán hàng";
            btnBanHang.TextAlign = ContentAlignment.MiddleLeft;
            btnBanHang.UseVisualStyleBackColor = false;
            btnBanHang.Click += btnBanHang_Click;
            // 
            // btnThucDon
            // 
            btnThucDon.BackColor = Color.FromArgb(75, 48, 37);
            btnThucDon.Cursor = Cursors.Hand;
            btnThucDon.FlatAppearance.BorderColor = Color.FromArgb(76, 46, 35);
            btnThucDon.FlatAppearance.BorderSize = 0;
            btnThucDon.FlatAppearance.MouseDownBackColor = Color.FromArgb(90, 55, 42);
            btnThucDon.FlatAppearance.MouseOverBackColor = Color.FromArgb(110, 70, 55);
            btnThucDon.FlatStyle = FlatStyle.Flat;
            btnThucDon.Font = new Font("Georgia", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnThucDon.ForeColor = Color.White;
            btnThucDon.Location = new Point(0, 153);
            btnThucDon.Name = "btnThucDon";
            btnThucDon.Padding = new Padding(20, 0, 0, 0);
            btnThucDon.Size = new Size(208, 49);
            btnThucDon.TabIndex = 1;
            btnThucDon.Text = "☕  Thực đơn";
            btnThucDon.TextAlign = ContentAlignment.MiddleLeft;
            btnThucDon.UseVisualStyleBackColor = false;
            // 
            // btnKhachHang
            // 
            btnKhachHang.BackColor = Color.FromArgb(75, 48, 37);
            btnKhachHang.Cursor = Cursors.Hand;
            btnKhachHang.FlatAppearance.BorderColor = Color.FromArgb(76, 46, 35);
            btnKhachHang.FlatAppearance.BorderSize = 0;
            btnKhachHang.FlatAppearance.MouseDownBackColor = Color.FromArgb(90, 55, 42);
            btnKhachHang.FlatAppearance.MouseOverBackColor = Color.FromArgb(110, 70, 55);
            btnKhachHang.FlatStyle = FlatStyle.Flat;
            btnKhachHang.Font = new Font("Georgia", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnKhachHang.ForeColor = Color.White;
            btnKhachHang.Location = new Point(0, 208);
            btnKhachHang.Name = "btnKhachHang";
            btnKhachHang.Padding = new Padding(20, 0, 0, 0);
            btnKhachHang.Size = new Size(208, 49);
            btnKhachHang.TabIndex = 1;
            btnKhachHang.Text = "👥  Khách hàng";
            btnKhachHang.TextAlign = ContentAlignment.MiddleLeft;
            btnKhachHang.UseVisualStyleBackColor = false;
            btnKhachHang.Click += button3_Click;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Georgia", 16.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(0, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(205, 64);
            lblLogo.TabIndex = 1;
            lblLogo.Text = "\nCOFFEE SHOP\n";
            // 
            // btnDangXuat
            // 
            btnDangXuat.BackColor = Color.FromArgb(76, 46, 35);
            btnDangXuat.Cursor = Cursors.Hand;
            btnDangXuat.FlatAppearance.BorderColor = Color.FromArgb(76, 46, 35);
            btnDangXuat.FlatAppearance.BorderSize = 0;
            btnDangXuat.FlatAppearance.MouseDownBackColor = Color.FromArgb(90, 55, 42);
            btnDangXuat.FlatAppearance.MouseOverBackColor = Color.FromArgb(110, 70, 55);
            btnDangXuat.FlatStyle = FlatStyle.Flat;
            btnDangXuat.Font = new Font("Georgia", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDangXuat.ForeColor = Color.White;
            btnDangXuat.Location = new Point(0, 479);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Padding = new Padding(20, 0, 0, 0);
            btnDangXuat.Size = new Size(208, 49);
            btnDangXuat.TabIndex = 4;
            btnDangXuat.Text = "🚪  Đăng xuất";
            btnDangXuat.TextAlign = ContentAlignment.MiddleLeft;
            btnDangXuat.UseVisualStyleBackColor = false;
            btnDangXuat.Click += button6_Click;
            // 
            // btnNhanVien
            // 
            btnNhanVien.BackColor = Color.FromArgb(75, 48, 37);
            btnNhanVien.Cursor = Cursors.Hand;
            btnNhanVien.FlatAppearance.BorderColor = Color.FromArgb(76, 46, 35);
            btnNhanVien.FlatAppearance.BorderSize = 0;
            btnNhanVien.FlatAppearance.MouseDownBackColor = Color.FromArgb(90, 55, 42);
            btnNhanVien.FlatAppearance.MouseOverBackColor = Color.FromArgb(110, 70, 55);
            btnNhanVien.FlatStyle = FlatStyle.Flat;
            btnNhanVien.Font = new Font("Georgia", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNhanVien.ForeColor = Color.White;
            btnNhanVien.Location = new Point(0, 263);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Padding = new Padding(20, 0, 0, 0);
            btnNhanVien.Size = new Size(208, 49);
            btnNhanVien.TabIndex = 2;
            btnNhanVien.Text = "\U0001f9d1‍💼  Nhân viên";
            btnNhanVien.TextAlign = ContentAlignment.MiddleLeft;
            btnNhanVien.UseVisualStyleBackColor = false;
            btnNhanVien.Click += button4_Click;
            // 
            // btnBaoCao
            // 
            btnBaoCao.BackColor = Color.FromArgb(75, 48, 37);
            btnBaoCao.Cursor = Cursors.Hand;
            btnBaoCao.FlatAppearance.BorderColor = Color.FromArgb(76, 46, 35);
            btnBaoCao.FlatAppearance.BorderSize = 0;
            btnBaoCao.FlatAppearance.MouseDownBackColor = Color.FromArgb(90, 55, 42);
            btnBaoCao.FlatAppearance.MouseOverBackColor = Color.FromArgb(110, 70, 55);
            btnBaoCao.FlatStyle = FlatStyle.Flat;
            btnBaoCao.Font = new Font("Georgia", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBaoCao.ForeColor = Color.White;
            btnBaoCao.Location = new Point(0, 318);
            btnBaoCao.Name = "btnBaoCao";
            btnBaoCao.Padding = new Padding(20, 0, 0, 0);
            btnBaoCao.Size = new Size(208, 49);
            btnBaoCao.TabIndex = 3;
            btnBaoCao.Text = "📊  Báo cáo";
            btnBaoCao.TextAlign = ContentAlignment.MiddleLeft;
            btnBaoCao.UseVisualStyleBackColor = false;
            // 
            // pnlTop
            // 
            pnlTop.Controls.Add(lblAdmin);
            pnlTop.Controls.Add(lblTieuDe);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.ForeColor = Color.FromArgb(75, 48, 37);
            pnlTop.Location = new Point(208, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(815, 60);
            pnlTop.TabIndex = 1;
            // 
            // lblAdmin
            // 
            lblAdmin.AutoSize = true;
            lblAdmin.Font = new Font("Georgia", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAdmin.ForeColor = Color.FromArgb(75, 48, 37);
            lblAdmin.Location = new Point(667, 25);
            lblAdmin.Name = "lblAdmin";
            lblAdmin.Padding = new Padding(0, 0, 15, 0);
            lblAdmin.Size = new Size(136, 18);
            lblAdmin.TabIndex = 1;
            lblAdmin.Text = "Xin chào, Admin";
            lblAdmin.TextAlign = ContentAlignment.MiddleRight;
            lblAdmin.Click += lblAdmin_Click;
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Georgia", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = Color.Black;
            lblTieuDe.Location = new Point(15, 15);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(149, 32);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Bán hàng";
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(245, 240, 235);
            pnlContent.Controls.Add(button1);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(208, 60);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(815, 468);
            pnlContent.TabIndex = 2;
            // 
            // button1
            // 
            button1.Location = new Point(319, 186);
            button1.Name = "button1";
            button1.Size = new Size(101, 53);
            button1.TabIndex = 0;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1023, 528);
            Controls.Add(pnlContent);
            Controls.Add(pnlTop);
            Controls.Add(pnlMenu);
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Quán Cà Phê";
            WindowState = FormWindowState.Maximized;
            pnlMenu.ResumeLayout(false);
            pnlMenu.PerformLayout();
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private Label lblLogo;
        private Panel pnlTop;
        private Label lblTieuDe;
        private Panel pnlContent;
        private Label lblAdmin;
        private Button btnBanHang;
        private Button btnKhachHang;
        private Button btnThucDon;
        private Button btnDangXuat;
        private Button btnNhanVien;
        private Button btnBaoCao;
        private Button button1;
    }
}
