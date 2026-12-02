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
            SuspendLayout();
            // 
            // btnPayes
            // 
            btnPayes.Location = new Point(14, 178);
            btnPayes.Margin = new Padding(3, 4, 3, 4);
            btnPayes.Name = "btnPayes";
            btnPayes.Size = new Size(262, 213);
            btnPayes.TabIndex = 0;
            btnPayes.Text = "Scones N Sweets";
            btnPayes.UseVisualStyleBackColor = true;
            btnPayes.Click += button1_Click;
            // 
            // btnRobertson
            // 
            btnRobertson.Location = new Point(282, 178);
            btnRobertson.Name = "btnRobertson";
            btnRobertson.Size = new Size(262, 213);
            btnRobertson.TabIndex = 1;
            btnRobertson.Text = "Pleasant Pastries";
            btnRobertson.UseVisualStyleBackColor = true;
            btnRobertson.Click += button2_Click;
            // 
            // btnDaly
            // 
            btnDaly.Location = new Point(550, 178);
            btnDaly.Name = "btnDaly";
            btnDaly.Size = new Size(262, 213);
            btnDaly.TabIndex = 2;
            btnDaly.Text = "Olive Branch Bakes";
            btnDaly.UseVisualStyleBackColor = true;
            btnDaly.Click += btnDaly_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Galatia SIL", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(14, 28);
            label1.Name = "label1";
            label1.Size = new Size(454, 58);
            label1.TabIndex = 3;
            label1.Text = "Group Admin Form";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            label2.Location = new Point(14, 154);
            label2.Name = "label2";
            label2.Size = new Size(86, 20);
            label2.TabIndex = 4;
            label2.Text = "Jacob Payes";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            label3.Location = new Point(282, 155);
            label3.Name = "label3";
            label3.Size = new Size(110, 20);
            label3.TabIndex = 4;
            label3.Text = "Jared Robertson";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            label4.Location = new Point(550, 155);
            label4.Name = "label4";
            label4.Size = new Size(85, 20);
            label4.TabIndex = 4;
            label4.Text = "Ashlyn Daly";
            // 
            // GroupAdminConsoleForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(826, 403);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnDaly);
            Controls.Add(btnRobertson);
            Controls.Add(btnPayes);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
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
    }
}
