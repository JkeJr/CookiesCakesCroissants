namespace CookiesCakesCroissants
{
    partial class LoginForm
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
            btnLogin = new Button();
            lblAdmin = new Label();
            btnCancel = new Button();
            lblUser = new Label();
            label2 = new Label();
            txtUserName = new TextBox();
            txtPassword = new TextBox();
            SuspendLayout();
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(92, 64, 51);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(420, 514);
            btnLogin.Margin = new Padding(6, 6, 6, 6);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(260, 70);
            btnLogin.TabIndex = 0;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // lblAdmin
            // 
            lblAdmin.AutoSize = true;
            lblAdmin.BackColor = Color.Transparent;
            lblAdmin.Font = new Font("Georgia", 22F);
            lblAdmin.ForeColor = Color.FromArgb(92, 64, 51);
            lblAdmin.Location = new Point(74, 36);
            lblAdmin.Margin = new Padding(6, 0, 6, 0);
            lblAdmin.Name = "lblAdmin";
            lblAdmin.Size = new Size(563, 67);
            lblAdmin.TabIndex = 1;
            lblAdmin.Text = "Administrator Login";
            lblAdmin.Click += lblAdmin_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(218, 181, 144);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.FromArgb(92, 64, 51);
            btnCancel.Location = new Point(45, 514);
            btnCancel.Margin = new Padding(6, 6, 6, 6);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(260, 70);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.BackColor = Color.Transparent;
            lblUser.Font = new Font("Georgia", 12F);
            lblUser.ForeColor = Color.FromArgb(92, 64, 51);
            lblUser.Location = new Point(45, 192);
            lblUser.Margin = new Padding(6, 0, 6, 0);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(161, 38);
            lblUser.TabIndex = 3;
            lblUser.Text = "Username";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Georgia", 12F);
            label2.ForeColor = Color.FromArgb(92, 64, 51);
            label2.Location = new Point(45, 311);
            label2.Margin = new Padding(6, 0, 6, 0);
            label2.Name = "label2";
            label2.Size = new Size(153, 38);
            label2.TabIndex = 4;
            label2.Text = "Password";
            // 
            // txtUserName
            // 
            txtUserName.BackColor = Color.White;
            txtUserName.BorderStyle = BorderStyle.FixedSingle;
            txtUserName.Font = new Font("Georgia", 12F);
            txtUserName.ForeColor = Color.FromArgb(92, 64, 51);
            txtUserName.Location = new Point(218, 191);
            txtUserName.Margin = new Padding(6, 6, 6, 6);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(271, 44);
            txtUserName.TabIndex = 5;
            //txtUserName.TextChanged += this.txtUserName_TextChanged;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Georgia", 12F);
            txtPassword.ForeColor = Color.FromArgb(92, 64, 51);
            txtPassword.Location = new Point(218, 310);
            txtPassword.Margin = new Padding(6, 6, 6, 6);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(271, 44);
            txtPassword.TabIndex = 6;
            txtPassword.UseSystemPasswordChar = true;
            //txtPassword.TextChanged += this.txtPassword_TextChanged;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(252, 243, 227);
            ClientSize = new Size(735, 640);
            Controls.Add(txtPassword);
            Controls.Add(txtUserName);
            Controls.Add(label2);
            Controls.Add(lblUser);
            Controls.Add(btnCancel);
            Controls.Add(lblAdmin);
            Controls.Add(btnLogin);
            Margin = new Padding(6, 6, 6, 6);
            Name = "LoginForm";
            Text = "LoginForm";
            //Load += this.LoginForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLogin;
        private Label lblAdmin;
        private Button btnCancel;
        private Label lblUser;
        private Label label2;
        private TextBox txtUserName;
        private TextBox txtPassword;
    }
}