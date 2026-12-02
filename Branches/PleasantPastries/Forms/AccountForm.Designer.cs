namespace OliveBranchBakes.Forms
{
    partial class AccountForm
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
            lblFirstName = new Label();
            txtFirstName = new TextBox();
            btnRegister = new Button();
            btnLogin = new Button();
            lblLastName = new Label();
            txtLastName = new TextBox();
            lblEmail = new Label();
            lblPassword = new Label();
            txtEmail = new TextBox();
            txtPassword = new TextBox();
            btnBackHome = new Button();
            SuspendLayout();
            // First Name
            lblFirstName.AutoSize = false;
            lblFirstName.Location = new Point(20, 17);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Text = "First Name:";

            txtFirstName.Location = new Point(150, 17);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(300, 27);
            txtFirstName.TabIndex = 0;
            // Last Name
            lblLastName.AutoSize = false;
            lblLastName.Location = new Point(20, 57);
            lblLastName.Name = "lblLastName";
            lblLastName.Text = "Last Name:";

            txtLastName.Location = new Point(150, 57);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(300, 27);
            txtLastName.TabIndex = 1;
            // Register Button
            btnRegister.Location = new Point(150, 220);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(140, 45);
            btnRegister.TabIndex = 2;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = true;
            
            // Login Button
            btnLogin.Location = new Point(310, 220);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(140, 45);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            
            // lblEmail
            lblEmail.AutoSize = false;
            lblEmail.Location = new Point(20, 97);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(57, 20);
            lblEmail.TabIndex = 0;
            lblEmail.Text = "Email : ";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = false;
            lblPassword.Location = new Point(20, 147);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(77, 20);
            lblPassword.TabIndex = 1;
            lblPassword.Text = "Password :";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(150, 97);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(300, 27);
            txtEmail.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(150, 147);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(300, 27);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnBackHome
            // 
            btnBackHome.Location = new Point(40, 296);
            btnBackHome.Name = "btnBackHome";
            btnBackHome.Size = new Size(180, 45);
            btnBackHome.TabIndex = 2;
            btnBackHome.Text = "Back To Home";
            btnBackHome.UseVisualStyleBackColor = true;
            btnBackHome.Click += btnBackHome_Click;
            // 
            // AccountForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 233);
            ClientSize = new Size(534, 391);
            Controls.Add(txtFirstName);
            Controls.Add(lblFirstName);
            Controls.Add(txtLastName);
            Controls.Add(lblLastName);
            Controls.Add(btnLogin);
            Controls.Add(btnRegister);
            Controls.Add(btnBackHome);
            Controls.Add(txtPassword);
            Controls.Add(txtEmail);
            Controls.Add(lblPassword);
            Controls.Add(lblEmail);
            Font = new Font("Segoe UI", 11F);
            Margin = new Padding(3, 4, 3, 4);
            Name = "AccountForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CustomerAccount";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEmail;
        private Label lblPassword;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private Button btnBackHome;
        private Button btnRegister;
        private Button btnLogin;
        private Label lblFirstName;
        private TextBox txtFirstName;
        private Label lblLastName;
        private TextBox txtLastName;   
    }
}