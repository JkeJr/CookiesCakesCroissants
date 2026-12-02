namespace OliveBranchBakes.Forms
{
    partial class OrderSummaryForm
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
            lblSummaryHeading = new Label();
            lblOrderItem = new Label();
            lblOrderTotal = new Label();
            btnBack = new Button();
            SuspendLayout();
            // 
            // lblSummaryHeading
            // 
            lblSummaryHeading.AutoSize = true;
            lblSummaryHeading.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSummaryHeading.ForeColor = Color.FromArgb(82, 101, 72);
            lblSummaryHeading.Location = new Point(40, 30);
            lblSummaryHeading.Name = "lblSummaryHeading";
            lblSummaryHeading.Size = new Size(221, 37);
            lblSummaryHeading.TabIndex = 0;
            lblSummaryHeading.Text = "Order Summary";
            // 
            // lblOrderItem
            // 
            lblOrderItem.AutoSize = false;
            lblOrderItem.Location = new Point(40, 100);
            lblOrderItem.Name = "lblOrderItem";
            lblOrderItem.Size = new Size(440, 150);
            lblOrderItem.AutoSize = false;
            lblOrderItem.TabIndex = 1;
            lblOrderItem.TextAlign = ContentAlignment.TopLeft;
            // 
            // lblOrderTotal
            // 
            lblOrderTotal.AutoSize = true;
            lblOrderTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOrderTotal.Location = new Point(40, 145);
            lblOrderTotal.Name = "lblOrderTotal";
            lblOrderTotal.Size = new Size(159, 21);
            lblOrderTotal.TabIndex = 2;
            lblOrderTotal.Text = "Sample total : $8.00";
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(82, 101, 72);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(40, 220);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(180, 45);
            btnBack.TabIndex = 3;
            btnBack.Text = "Back To Bakery";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // OrderSummaryForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 233);
            ClientSize = new Size(534, 391);
            Controls.Add(btnBack);
            Controls.Add(lblOrderTotal);
            Controls.Add(lblOrderItem);
            Controls.Add(lblSummaryHeading);
            Font = new Font("Segoe UI", 11F);
            ForeColor = SystemColors.ControlText;
            Margin = new Padding(3, 4, 3, 4);
            Name = "OrderSummaryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Order Summary";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSummaryHeading;
        private Label lblOrderItem;
        private Label lblOrderTotal;
        private Button btnBack;
    }
}