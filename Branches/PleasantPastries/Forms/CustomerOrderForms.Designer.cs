namespace OliveBranchBakes.Forms
{
    partial class DalyCustomerOrderForm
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
            lblBakeryHeading = new Label();
            lblProductsHeading = new Label();
            btnBackHome = new Button();
            btnViewOrder = new Button();
            flpProducts = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // lblBakeryHeading
            // 
            lblBakeryHeading.AutoSize = true;
            lblBakeryHeading.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBakeryHeading.ForeColor = Color.FromArgb(82, 101, 72);
            lblBakeryHeading.Location = new Point(35, 30);
            lblBakeryHeading.Name = "lblBakeryHeading";
            lblBakeryHeading.Size = new Size(305, 45);
            lblBakeryHeading.TabIndex = 0;
            lblBakeryHeading.Text = "Olive Branch Bakes";
            // 
            // lblProductsHeading
            // 
            lblProductsHeading.AutoSize = true;
            lblProductsHeading.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProductsHeading.ForeColor = Color.FromArgb(82, 101, 72);
            lblProductsHeading.Location = new Point(40, 140);
            lblProductsHeading.Name = "lblProductsHeading";
            lblProductsHeading.Size = new Size(173, 30);
            lblProductsHeading.TabIndex = 2;
            lblProductsHeading.Text = "Bakery Favorites";
            // 
            // btnBackHome
            // 
            btnBackHome.BackColor = Color.FromArgb(82, 101, 72);
            btnBackHome.FlatStyle = FlatStyle.Flat;
            btnBackHome.ForeColor = Color.White;
            btnBackHome.Location = new Point(40, 550);
            btnBackHome.Name = "btnBackHome";
            btnBackHome.Size = new Size(150, 45);
            btnBackHome.TabIndex = 0;
            btnBackHome.Text = "Back To Home";
            btnBackHome.UseVisualStyleBackColor = false;
            btnBackHome.Click += btnBackHome_Click;
            // 
            // btnViewOrder
            // 
            btnViewOrder.BackColor = Color.FromArgb(82, 101, 72);
            btnViewOrder.FlatStyle = FlatStyle.Flat;
            btnViewOrder.ForeColor = Color.White;
            btnViewOrder.Location = new Point(220, 550);
            btnViewOrder.Name = "btnViewOrder";
            btnViewOrder.Size = new Size(200, 45);
            btnViewOrder.TabIndex = 1;
            btnViewOrder.Text = "View Order Summary";
            btnViewOrder.UseVisualStyleBackColor = false;
            btnViewOrder.Click += btnViewOrder_Click;
            // 
            // flpProducts
            // 
            flpProducts.AutoScroll = true;
            flpProducts.BorderStyle = BorderStyle.FixedSingle;
            flpProducts.FlowDirection = FlowDirection.TopDown;
            flpProducts.Location = new Point(40, 190);
            flpProducts.Name = "flpProducts";
            flpProducts.Size = new Size(900, 330);
            flpProducts.TabIndex = 6;
            flpProducts.WrapContents = false;
            // 
            // CustomerOrderForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 233);
            ClientSize = new Size(1010, 815);
            Controls.Add(flpProducts);
            Controls.Add(btnViewOrder);
            Controls.Add(btnBackHome);
            Controls.Add(lblProductsHeading);
            Controls.Add(lblBakeryHeading);
            Font = new Font("Segoe UI", 11F);
            Margin = new Padding(3, 4, 3, 4);
            Name = "CustomerOrderForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Olive Branch Bakes";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBakeryHeading;
        private Label lblProductsHeading;
        private Button btnBackHome;
        private Button btnViewOrder;
        private FlowLayoutPanel flpProducts;
    }
}