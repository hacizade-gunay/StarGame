namespace StarGame
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlUst = new Panel();
            pnlCizgi = new Panel();
            btnBasla = new Button();
            lblXal = new Label();
            lblVaxt = new Label();
            pnlUst.SuspendLayout();
            SuspendLayout();
            //
            // pnlUst
            //
            pnlUst.Controls.Add(pnlCizgi);
            pnlUst.Controls.Add(lblVaxt);
            pnlUst.Controls.Add(lblXal);
            pnlUst.Controls.Add(btnBasla);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(600, 55);
            pnlUst.TabIndex = 0;
            //
            // pnlCizgi
            //
            pnlCizgi.BackColor = Color.Silver;
            pnlCizgi.Dock = DockStyle.Bottom;
            pnlCizgi.Location = new Point(0, 54);
            pnlCizgi.Name = "pnlCizgi";
            pnlCizgi.Size = new Size(600, 1);
            pnlCizgi.TabIndex = 3;
            //
            // btnBasla
            //
            btnBasla.Font = new Font("Segoe UI", 10F);
            btnBasla.Location = new Point(13, 10);
            btnBasla.Name = "btnBasla";
            btnBasla.Size = new Size(107, 35);
            btnBasla.TabIndex = 0;
            btnBasla.Text = "Başla";
            btnBasla.UseVisualStyleBackColor = true;
            btnBasla.Click += BtnBasla_Click;
            //
            // lblXal
            //
            lblXal.AutoSize = true;
            lblXal.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblXal.Location = new Point(150, 14);
            lblXal.Name = "lblXal";
            lblXal.Size = new Size(70, 25);
            lblXal.TabIndex = 1;
            lblXal.Text = "Xal: 0";
            //
            // lblVaxt
            //
            lblVaxt.AutoSize = true;
            lblVaxt.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblVaxt.Location = new Point(460, 14);
            lblVaxt.Name = "lblVaxt";
            lblVaxt.Size = new Size(95, 25);
            lblVaxt.TabIndex = 2;
            lblVaxt.Text = "Vaxt: 30";
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 450);
            Controls.Add(pnlUst);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ulduz toplama";
            Load += Form1_Load;
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUst;
        private Panel pnlCizgi;
        private Button btnBasla;
        private Label lblXal;
        private Label lblVaxt;
    }
}
