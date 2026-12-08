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
            lblSub = new Label();
            SuspendLayout();
            // 
            // btnPayes
            // 
            btnPayes.BackColor = Color.FromArgb(221, 184, 146);
            btnPayes.Cursor = Cursors.Hand;
            btnPayes.FlatAppearance.BorderSize = 0;
            btnPayes.FlatStyle = FlatStyle.Flat;
            btnPayes.Font = new Font("Georgia", 12F);
            btnPayes.ForeColor = Color.FromArgb(92, 64, 51);
            btnPayes.Location = new Point(22, 286);
            btnPayes.Margin = new Padding(6, 6, 6, 6);
            btnPayes.Name = "btnPayes";
            btnPayes.Size = new Size(425, 341);
            btnPayes.TabIndex = 0;
            btnPayes.Text = "Scones N Sweets";
            btnPayes.UseVisualStyleBackColor = false;
            btnPayes.Click += button1_Click;
            // 
            // btnRobertson
            // 
            btnRobertson.BackColor = Color.FromArgb(232, 196, 196);
            btnRobertson.Cursor = Cursors.Hand;
            btnRobertson.FlatAppearance.BorderSize = 0;
            btnRobertson.FlatStyle = FlatStyle.Flat;
            btnRobertson.Font = new Font("Georgia", 12F);
            btnRobertson.ForeColor = Color.FromArgb(92, 64, 51);
            btnRobertson.Location = new Point(459, 286);
            btnRobertson.Margin = new Padding(6, 4, 6, 4);
            btnRobertson.Name = "btnRobertson";
            btnRobertson.Size = new Size(425, 341);
            btnRobertson.TabIndex = 1;
            btnRobertson.Text = "Pleasant Pastries";
            btnRobertson.UseVisualStyleBackColor = false;
            btnRobertson.Click += button2_Click;
            // 
            // btnDaly
            // 
            btnDaly.BackColor = Color.FromArgb(163, 177, 138);
            btnDaly.Cursor = Cursors.Hand;
            btnDaly.FlatAppearance.BorderSize = 0;
            btnDaly.FlatStyle = FlatStyle.Flat;
            btnDaly.Font = new Font("Georgia", 12F);
            btnDaly.ForeColor = Color.FromArgb(92, 64, 51);
            btnDaly.Location = new Point(893, 286);
            btnDaly.Margin = new Padding(6, 4, 6, 4);
            btnDaly.Name = "btnDaly";
            btnDaly.Size = new Size(425, 341);
            btnDaly.TabIndex = 2;
            btnDaly.Text = "Olive Branch Bakes";
            btnDaly.UseVisualStyleBackColor = false;
            btnDaly.Click += btnDaly_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Georgia", 28.2F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(92, 64, 51);
            label1.Location = new Point(22, 45);
            label1.Margin = new Padding(6, 0, 6, 0);
            label1.Name = "label1";
            label1.Size = new Size(935, 87);
            label1.TabIndex = 3;
            label1.Text = "Bakery Administration";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Georgia", 10F, FontStyle.Italic);
            label2.ForeColor = Color.FromArgb(92, 64, 51);
            label2.Location = new Point(22, 247);
            label2.Margin = new Padding(6, 0, 6, 0);
            label2.Name = "label2";
            label2.Size = new Size(163, 31);
            label2.TabIndex = 4;
            label2.Text = "Jacob Payes";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Georgia", 10F, FontStyle.Italic);
            label3.ForeColor = Color.FromArgb(92, 64, 51);
            label3.Location = new Point(459, 247);
            label3.Margin = new Padding(6, 0, 6, 0);
            label3.Name = "label3";
            label3.Size = new Size(217, 31);
            label3.TabIndex = 4;
            label3.Text = "Jared Robertson";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Georgia", 10F, FontStyle.Italic);
            label4.ForeColor = Color.FromArgb(92, 64, 51);
            label4.Location = new Point(893, 247);
            label4.Margin = new Padding(6, 0, 6, 0);
            label4.Name = "label4";
            label4.Size = new Size(164, 31);
            label4.TabIndex = 4;
            label4.Text = "Ashlyn Daly";
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Location = new Point(1068, 19);
            lblUserName.Margin = new Padding(6, 0, 6, 0);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(0, 32);
            lblUserName.TabIndex = 5;
            lblUserName.TextAlign = ContentAlignment.TopRight;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(92, 64, 51);
            btnLogout.Font = new Font("Georgia", 12F);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(1068, 57);
            btnLogout.Margin = new Padding(6, 6, 6, 6);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(251, 79);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // lblSub
            // 
            lblSub.AutoSize = true;
            lblSub.BackColor = Color.Transparent;
            lblSub.Font = new Font("Georgia", 12F);
            lblSub.ForeColor = Color.FromArgb(92, 64, 51);
            lblSub.Location = new Point(36, 132);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(390, 38);
            lblSub.TabIndex = 7;
            lblSub.Text = "Select a bakery to manage.";
            // 
            // GroupAdminConsoleForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 245, 230);
            ClientSize = new Size(1393, 728);
            Controls.Add(lblSub);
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
            Margin = new Padding(6, 6, 6, 6);
            Name = "GroupAdminConsoleForm";
            Text = "Cookies, Cakes, & Croissants";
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
        private Label lblSub;
    }
}
