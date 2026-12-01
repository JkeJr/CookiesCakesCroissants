namespace OliveBranchBakes.Forms
{
    partial class AdminConsoleForm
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
            lblAdminHeading = new Label();
            btnManagerProducts = new Button();
            btnManageOrders = new Button();
            btnManageCustomers = new Button();
            btnBackHome = new Button();
            SuspendLayout();
            // 
            // lblAdminHeading
            // 
            lblAdminHeading.AutoSize = true;
            lblAdminHeading.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAdminHeading.ForeColor = Color.FromArgb(82, 101, 72);
            lblAdminHeading.Location = new Point(40, 35);
            lblAdminHeading.Name = "lblAdminHeading";
            lblAdminHeading.Size = new Size(307, 37);
            lblAdminHeading.TabIndex = 0;
            lblAdminHeading.Text = "Bakery Administration";
            // 
            // btnManagerProducts
            // 
            btnManagerProducts.Location = new Point(40, 109);
            btnManagerProducts.Name = "btnManagerProducts";
            btnManagerProducts.Size = new Size(220, 50);
            btnManagerProducts.TabIndex = 1;
            btnManagerProducts.Text = "Manage Products";
            btnManagerProducts.UseVisualStyleBackColor = true;
            // 
            // btnManageOrders
            // 
            btnManageOrders.Location = new Point(40, 185);
            btnManageOrders.Name = "btnManageOrders";
            btnManageOrders.Size = new Size(220, 50);
            btnManageOrders.TabIndex = 2;
            btnManageOrders.Text = "Manage Orders";
            btnManageOrders.UseVisualStyleBackColor = true;
            // 
            // btnManageCustomers
            // 
            btnManageCustomers.Location = new Point(40, 260);
            btnManageCustomers.Name = "btnManageCustomers";
            btnManageCustomers.Size = new Size(220, 50);
            btnManageCustomers.TabIndex = 3;
            btnManageCustomers.Text = "Manage Customers";
            btnManageCustomers.UseVisualStyleBackColor = true;
            // 
            // btnBackHome
            // 
            btnBackHome.Location = new Point(40, 531);
            btnBackHome.Name = "btnBackHome";
            btnBackHome.Size = new Size(180, 45);
            btnBackHome.TabIndex = 4;
            btnBackHome.Text = "Back To Home";
            btnBackHome.UseVisualStyleBackColor = true;
            btnBackHome.Click += btnBackHome_Click;
            // 
            // AdminConsoleForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 233);
            ClientSize = new Size(884, 611);
            Controls.Add(btnBackHome);
            Controls.Add(btnManageCustomers);
            Controls.Add(btnManageOrders);
            Controls.Add(btnManagerProducts);
            Controls.Add(lblAdminHeading);
            Font = new Font("Segoe UI", 11F);
            Margin = new Padding(3, 4, 3, 4);
            Name = "AdminConsoleForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Olive Branch Bakes - Admin Console";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAdminHeading;
        private Button btnManagerProducts;
        private Button btnManageOrders;
        private Button btnManageCustomers;
        private Button btnBackHome;
    }
}