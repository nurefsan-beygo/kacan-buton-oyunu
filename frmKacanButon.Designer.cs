namespace Sube2.HelloWindowsApp
{
    partial class frmKacanButon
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
            button1 = new Button();
            pnlBilgi = new Panel();
            lblOyuncuBilgisi = new Label();
            lblSkor = new Label();
            pnlBilgi.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(237, 205);
            button1.Name = "button1";
            button1.Size = new Size(95, 91);
            button1.TabIndex = 0;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.MouseEnter += button1_MouseEnter;
            // 
            // pnlBilgi
            // 
            pnlBilgi.BackColor = Color.FromArgb(192, 192, 255);
            pnlBilgi.Controls.Add(lblOyuncuBilgisi);
            pnlBilgi.Controls.Add(lblSkor);
            pnlBilgi.Location = new Point(640, 12);
            pnlBilgi.Name = "pnlBilgi";
            pnlBilgi.Size = new Size(148, 532);
            pnlBilgi.TabIndex = 1;
            // 
            // lblOyuncuBilgisi
            // 
            lblOyuncuBilgisi.Font = new Font("Times New Roman", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblOyuncuBilgisi.Location = new Point(28, 31);
            lblOyuncuBilgisi.Name = "lblOyuncuBilgisi";
            lblOyuncuBilgisi.Size = new Size(97, 130);
            lblOyuncuBilgisi.TabIndex = 5;
            lblOyuncuBilgisi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSkor
            // 
            lblSkor.AutoSize = true;
            lblSkor.Location = new Point(68, 228);
            lblSkor.Name = "lblSkor";
            lblSkor.Size = new Size(0, 20);
            lblSkor.TabIndex = 3;
            // 
            // frmKacanButon
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 556);
            Controls.Add(pnlBilgi);
            Controls.Add(button1);
            Name = "frmKacanButon";
            Text = "frmKacanButon";
            Load += frmKacanButon_Load;
            SizeChanged += frmKacanButon_SizeChanged;
            pnlBilgi.ResumeLayout(false);
            pnlBilgi.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Panel pnlBilgi;
        private Label lblSkor;
        public Label lblOyuncuBilgisi;
    }
}