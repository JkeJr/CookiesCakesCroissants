namespace OliveBranchBakes.Forms
{
    partial class AdminLoginForm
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
            txtUsername = new TextBox();
            lblUsername = new Label();
            txtAdminPassword = new TextBox();
            lblAdminPassword = new Label();
            btnBackHome = new Button();
            btnLogin = new Button();
            SuspendLayout();
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(40, 75);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(300, 27);
            txtUsername.TabIndex = 0;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(40, 50);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(75, 20);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username";
            // 
            // txtAdminPassword
            // 
            txtAdminPassword.Location = new Point(40, 150);
            txtAdminPassword.Name = "txtAdminPassword";
            txtAdminPassword.Size = new Size(300, 27);
            txtAdminPassword.TabIndex = 1;
            txtAdminPassword.UseSystemPasswordChar = true;
            // 
            // lblAdminPassword
            // 
            lblAdminPassword.AutoSize = true;
            lblAdminPassword.Location = new Point(40, 125);
            lblAdminPassword.Name = "lblAdminPassword";
            lblAdminPassword.Size = new Size(70, 20);
            lblAdminPassword.TabIndex = 3;
            lblAdminPassword.Text = "Password";
            // 
            // btnBackHome
            // 
            btnBackHome.Location = new Point(40, 290);
            btnBackHome.Name = "btnBackHome";
            btnBackHome.Size = new Size(180, 45);
            btnBackHome.TabIndex = 3;
            btnBackHome.Text = "Back to Home";
            btnBackHome.UseVisualStyleBackColor = true;
            btnBackHome.Click += btnBackHome_Click;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(40, 220);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(220, 45);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // AdminLoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 233);
            ClientSize = new Size(534, 391);
            Controls.Add(btnLogin);
            Controls.Add(btnBackHome);
            Controls.Add(lblAdminPassword);
            Controls.Add(txtAdminPassword);
            Controls.Add(lblUsername);
            Controls.Add(txtUsername);
            Font = new Font("Segoe UI", 11F);
            Margin = new Padding(3, 4, 3, 4);
            Name = "AdminLoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Administrator Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUsername;
        private Label lblUsername;
        private TextBox txtAdminPassword;
        private Label lblAdminPassword;
        private Button btnBackHome;
        private Button btnLogin;
    }
}