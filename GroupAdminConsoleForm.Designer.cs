namespace CookiesCakesCroissants
{
    partial class GroupAdminConsoleForm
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
            btnPayes = new Button();
            btnRobertson = new Button();
            btnDaly = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            lblUserName = new Label();
            btnLogout = new Button();
            SuspendLayout();
            // 
            // btnPayes
            // 
            btnPayes.Location = new Point(12, 134);
            btnPayes.Name = "btnPayes";
            btnPayes.Size = new Size(229, 160);
            btnPayes.TabIndex = 0;
            btnPayes.Text = "Scones N Sweets";
            btnPayes.UseVisualStyleBackColor = true;
            btnPayes.Click += button1_Click;
            // 
            // btnRobertson
            // 
            btnRobertson.Location = new Point(247, 134);
            btnRobertson.Margin = new Padding(3, 2, 3, 2);
            btnRobertson.Name = "btnRobertson";
            btnRobertson.Size = new Size(229, 160);
            btnRobertson.TabIndex = 1;
            btnRobertson.Text = "Pleasant Pastries";
            btnRobertson.UseVisualStyleBackColor = true;
            btnRobertson.Click += button2_Click;
            // 
            // btnDaly
            // 
            btnDaly.Location = new Point(481, 134);
            btnDaly.Margin = new Padding(3, 2, 3, 2);
            btnDaly.Name = "btnDaly";
            btnDaly.Size = new Size(229, 160);
            btnDaly.TabIndex = 2;
            btnDaly.Text = "Olive Branch Bakes";
            btnDaly.UseVisualStyleBackColor = true;
            btnDaly.Click += btnDaly_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 21);
            label1.Name = "label1";
            label1.Size = new Size(360, 44);
            label1.TabIndex = 3;
            label1.Text = "Group Admin Form";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            label2.Location = new Point(12, 116);
            label2.Name = "label2";
            label2.Size = new Size(70, 15);
            label2.TabIndex = 4;
            label2.Text = "Jacob Payes";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            label3.Location = new Point(247, 116);
            label3.Name = "label3";
            label3.Size = new Size(90, 15);
            label3.TabIndex = 4;
            label3.Text = "Jared Robertson";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            label4.Location = new Point(481, 116);
            label4.Name = "label4";
            label4.Size = new Size(71, 15);
            label4.TabIndex = 4;
            label4.Text = "Ashlyn Daly";
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Location = new Point(575, 9);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(0, 15);
            lblUserName.TabIndex = 5;
            lblUserName.TextAlign = ContentAlignment.TopRight;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(575, 41);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(135, 23);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // GroupAdminConsoleForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(723, 302);
            Controls.Add(btnLogout);
            Controls.Add(lblUserName);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnDaly);
            Controls.Add(btnRobertson);
            Controls.Add(btnPayes);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "GroupAdminConsoleForm";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnPayes;
        private Button btnRobertson;
        private Button btnDaly;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lblUserName;
        private Button btnLogout;
    }
}
