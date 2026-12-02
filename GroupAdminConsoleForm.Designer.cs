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
            button2 = new Button();
            SuspendLayout();
            // 
            // btnPayes
            // 
            btnPayes.Location = new Point(14, 211);
            btnPayes.Margin = new Padding(3, 4, 3, 4);
            btnPayes.Name = "btnPayes";
            btnPayes.Size = new Size(262, 211);
            btnPayes.TabIndex = 0;
            btnPayes.Text = "Scones N Sweets";
            btnPayes.UseVisualStyleBackColor = true;
            btnPayes.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(282, 211);
            button2.Name = "button2";
            button2.Size = new Size(262, 211);
            button2.TabIndex = 1;
            button2.Text = "Pleasant Pastries";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // GroupAdminConsoleForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(button2);
            Controls.Add(btnPayes);
            Margin = new Padding(3, 4, 3, 4);
            Name = "GroupAdminConsoleForm";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnPayes;
        private Button button2;
    }
}
