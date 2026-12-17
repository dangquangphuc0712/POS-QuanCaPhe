namespace POSQuanCaPhe
{
    partial class FrmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLogin));
            pnlBrand = new Panel();
            pnlLogin = new Panel();
            picBrandBackground = new PictureBox();
            lblTitle = new Label();
            lblSubtitle = new Label();
            txtUsername = new TextBox();
            textBox2 = new TextBox();
            button1 = new Button();
            chkRemember = new CheckBox();
            lblForgotPassword = new Label();
            pnlBrand.SuspendLayout();
            pnlLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picBrandBackground).BeginInit();
            SuspendLayout();
            // 
            // pnlBrand
            // 
            pnlBrand.BackColor = Color.FromArgb(59, 36, 24);
            pnlBrand.Controls.Add(picBrandBackground);
            pnlBrand.Location = new Point(0, 0);
            pnlBrand.Name = "pnlBrand";
            pnlBrand.Size = new Size(490, 608);
            pnlBrand.TabIndex = 0;
            // 
            // pnlLogin
            // 
            pnlLogin.Controls.Add(lblForgotPassword);
            pnlLogin.Controls.Add(chkRemember);
            pnlLogin.Controls.Add(button1);
            pnlLogin.Controls.Add(textBox2);
            pnlLogin.Controls.Add(txtUsername);
            pnlLogin.Controls.Add(lblSubtitle);
            pnlLogin.Controls.Add(lblTitle);
            pnlLogin.Cursor = Cursors.Hand;
            pnlLogin.Font = new Font("Georgia", 7.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            pnlLogin.ForeColor = Color.FromArgb(75, 48, 37);
            pnlLogin.Location = new Point(491, 0);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(539, 605);
            pnlLogin.TabIndex = 1;
            // 
            // picBrandBackground
            // 
            picBrandBackground.Image = (Image)resources.GetObject("picBrandBackground.Image");
            picBrandBackground.Location = new Point(0, -32);
            picBrandBackground.Name = "picBrandBackground";
            picBrandBackground.Size = new Size(500, 650);
            picBrandBackground.SizeMode = PictureBoxSizeMode.StretchImage;
            picBrandBackground.TabIndex = 0;
            picBrandBackground.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Georgia", 30F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(75, 48, 37);
            lblTitle.Location = new Point(167, 46);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(192, 73);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Login";
            // 
            // lblSubtitle
            // 
            lblSubtitle.Location = new Point(167, 119);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(192, 36);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Login to your account";
            lblSubtitle.Click += lblSubtitle_Click;
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtUsername.ForeColor = Color.FromArgb(75, 48, 37);
            txtUsername.Location = new Point(98, 158);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(330, 25);
            txtUsername.TabIndex = 2;
            txtUsername.Text = "✉️ Email Address";
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox2.ForeColor = Color.FromArgb(75, 48, 37);
            textBox2.Location = new Point(98, 210);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(330, 25);
            textBox2.TabIndex = 3;
            textBox2.Text = "🔒 Password";
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(89, 53, 31);
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.White;
            button1.Location = new Point(98, 313);
            button1.Name = "button1";
            button1.Size = new Size(330, 41);
            button1.TabIndex = 5;
            button1.Text = "Login";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // chkRemember
            // 
            chkRemember.AutoSize = true;
            chkRemember.Location = new Point(98, 251);
            chkRemember.Name = "chkRemember";
            chkRemember.Size = new Size(119, 20);
            chkRemember.TabIndex = 6;
            chkRemember.Text = "Remember me";
            chkRemember.UseVisualStyleBackColor = true;
            // 
            // lblForgotPassword
            // 
            lblForgotPassword.AutoSize = true;
            lblForgotPassword.Location = new Point(98, 285);
            lblForgotPassword.Name = "lblForgotPassword";
            lblForgotPassword.Size = new Size(121, 16);
            lblForgotPassword.TabIndex = 7;
            lblForgotPassword.Text = "Forgot Password?";
            // 
            // FrmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 241, 231);
            ClientSize = new Size(1026, 603);
            Controls.Add(pnlLogin);
            Controls.Add(pnlBrand);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "COFFEE SHOP - ĐĂNG NHẬP";
            pnlBrand.ResumeLayout(false);
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picBrandBackground).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlBrand;
        private Panel pnlLogin;
        private PictureBox picBrandBackground;
        private Label lblTitle;
        private Label lblSubtitle;
        private TextBox textBox2;
        private TextBox txtUsername;
        private Button button1;
        private Label lblForgotPassword;
        private CheckBox chkRemember;
    }
}