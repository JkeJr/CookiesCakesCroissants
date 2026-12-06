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
            btnLogin.Location = new Point(226, 241);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(140, 33);
            btnLogin.TabIndex = 0;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // lblAdmin
            // 
            lblAdmin.AutoSize = true;
            lblAdmin.Font = new Font("Segoe UI", 12F);
            lblAdmin.Location = new Point(24, 22);
            lblAdmin.Name = "lblAdmin";
            lblAdmin.Size = new Size(149, 21);
            lblAdmin.TabIndex = 1;
            lblAdmin.Text = "Administrator Login";
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(24, 241);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(140, 33);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 10F);
            lblUser.Location = new Point(24, 90);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(71, 19);
            lblUser.TabIndex = 3;
            lblUser.Text = "Username";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(24, 146);
            label2.Name = "label2";
            label2.Size = new Size(67, 19);
            label2.TabIndex = 4;
            label2.Text = "Password";
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(97, 89);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(148, 23);
            txtUserName.TabIndex = 5;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(97, 145);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(148, 23);
            txtPassword.TabIndex = 6;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(396, 300);
            Controls.Add(txtPassword);
            Controls.Add(txtUserName);
            Controls.Add(label2);
            Controls.Add(lblUser);
            Controls.Add(btnCancel);
            Controls.Add(lblAdmin);
            Controls.Add(btnLogin);
            Name = "LoginForm";
            Text = "LoginForm";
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