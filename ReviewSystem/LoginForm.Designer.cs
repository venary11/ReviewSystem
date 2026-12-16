namespace ReviewSystem
{
    partial class LoginForm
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
            lblHotelName = new Label();
            txtLogin = new TextBox();
            btnLogin = new Button();
            btnGuest = new Button();
            lblSubtitle = new Label();
            lblLogin = new Label();
            lblPassword = new Label();
            lblInfo = new Label();
            txtPassword = new TextBox();
            SuspendLayout();
            // 
            // lblHotelName
            // 
            lblHotelName.AutoSize = true;
            lblHotelName.Location = new Point(297, 32);
            lblHotelName.Name = "lblHotelName";
            lblHotelName.Size = new Size(134, 15);
            lblHotelName.TabIndex = 0;
            lblHotelName.Text = "GRAND PALACE HOTEL";
            // 
            // txtLogin
            // 
            txtLogin.Location = new Point(72, 122);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(496, 23);
            txtLogin.TabIndex = 1;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(107, 317);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(207, 81);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "\tВойти";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnGuest
            // 
            btnGuest.Location = new Point(452, 317);
            btnGuest.Name = "btnGuest";
            btnGuest.Size = new Size(207, 81);
            btnGuest.TabIndex = 3;
            btnGuest.Text = "Войти как гость";
            btnGuest.UseVisualStyleBackColor = true;
            btnGuest.Click += btnGuest_Click;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(297, 47);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(148, 15);
            lblSubtitle.TabIndex = 4;
            lblSubtitle.Text = "Система отзывов гостей";
            // 
            // lblLogin
            // 
            lblLogin.AutoSize = true;
            lblLogin.Location = new Point(72, 104);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(140, 15);
            lblLogin.TabIndex = 5;
            lblLogin.Text = "Логин администратора";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(72, 171);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(50, 15);
            lblPassword.TabIndex = 6;
            lblPassword.Text = "Пароль";
            // 
            // lblInfo
            // 
            lblInfo.AutoSize = true;
            lblInfo.Location = new Point(325, 426);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(120, 15);
            lblInfo.TabIndex = 7;
            lblInfo.Text = "Добро пожаловать!";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(72, 189);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(496, 23);
            txtPassword.TabIndex = 8;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtPassword);
            Controls.Add(lblInfo);
            Controls.Add(lblPassword);
            Controls.Add(lblLogin);
            Controls.Add(lblSubtitle);
            Controls.Add(btnGuest);
            Controls.Add(btnLogin);
            Controls.Add(txtLogin);
            Controls.Add(lblHotelName);
            Name = "LoginForm";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHotelName;
        private TextBox txtLogin;
        private Button btnLogin;
        private Button btnGuest;
        private Label lblSubtitle;
        private Label lblLogin;
        private Label lblPassword;
        private Label lblInfo;
        private TextBox txtPassword;
    }
}
