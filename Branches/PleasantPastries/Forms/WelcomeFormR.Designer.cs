namespace OliveBranchBakes
{
    partial class WelcomeFormR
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
            lblBakeryName = new Label();
            btnBrowseBakery = new Button();
            btnCustomerAccount = new Button();
            btnAdministrator = new Button();
            SuspendLayout();
            // 
            // lblBakeryName
            // 
            lblBakeryName.AutoSize = true;
            lblBakeryName.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBakeryName.ForeColor = Color.FromArgb(82, 101, 72);
            lblBakeryName.Location = new Point(50, 49);
            lblBakeryName.Margin = new Padding(4, 0, 4, 0);
            lblBakeryName.Name = "lblBakeryName";
            lblBakeryName.Size = new Size(334, 47);
            lblBakeryName.TabIndex = 0;
            lblBakeryName.Text = "Olive Branch Bakes";
            // 
            // btnBrowseBakery
            // 
            btnBrowseBakery.BackColor = Color.FromArgb(82, 101, 72);
            btnBrowseBakery.FlatStyle = FlatStyle.Flat;
            btnBrowseBakery.ForeColor = Color.White;
            btnBrowseBakery.Location = new Point(40, 159);
            btnBrowseBakery.Margin = new Padding(4);
            btnBrowseBakery.Name = "btnBrowseBakery";
            btnBrowseBakery.Size = new Size(260, 55);
            btnBrowseBakery.TabIndex = 2;
            btnBrowseBakery.Text = "Take a Browse";
            btnBrowseBakery.UseVisualStyleBackColor = false;
            btnBrowseBakery.Click += btnBrowseBakery_Click;
            // 
            // btnCustomerAccount
            // 
            btnCustomerAccount.BackColor = Color.FromArgb(231, 189, 98);
            btnCustomerAccount.FlatStyle = FlatStyle.Flat;
            btnCustomerAccount.ForeColor = Color.FromArgb(85, 60, 40);
            btnCustomerAccount.Location = new Point(40, 230);
            btnCustomerAccount.Name = "btnCustomerAccount";
            btnCustomerAccount.Size = new Size(260, 55);
            btnCustomerAccount.TabIndex = 3;
            btnCustomerAccount.Text = "Customer Account";
            btnCustomerAccount.UseVisualStyleBackColor = false;
            btnCustomerAccount.Click += btnCustomerAccount_Click;
            // 
            // btnAdministrator
            // 
            btnAdministrator.BackColor = Color.FromArgb(121, 86, 61);
            btnAdministrator.FlatStyle = FlatStyle.Flat;
            btnAdministrator.ForeColor = Color.White;
            btnAdministrator.Location = new Point(40, 300);
            btnAdministrator.Name = "btnAdministrator";
            btnAdministrator.Size = new Size(260, 55);
            btnAdministrator.TabIndex = 4;
            btnAdministrator.Text = "Administrator";
            btnAdministrator.UseVisualStyleBackColor = false;
            btnAdministrator.Click += btnAdministrator_Click;
            // 
            // WelcomeForm
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 233);
            ClientSize = new Size(685, 391);
            Controls.Add(btnAdministrator);
            Controls.Add(btnCustomerAccount);
            Controls.Add(btnBrowseBakery);
            Controls.Add(lblBakeryName);
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            MinimumSize = new Size(550, 430);
            Name = "WelcomeForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Olive Branch Bakes";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBakeryName;
        private Button btnBrowseBakery;
        private Button btnCustomerAccount;
        private Button btnAdministrator;
    }
}
