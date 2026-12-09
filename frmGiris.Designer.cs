namespace Sube2.HelloWindowsApp
{
    partial class frmGiris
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
            grpKullaniciBilgi = new GroupBox();
            btngiris = new Button();
            lblSoyadı = new Label();
            lblAd = new Label();
            txtSoyad = new TextBox();
            txtAd = new TextBox();
            grpSeviye = new GroupBox();
            rdKolay = new RadioButton();
            rdOrta = new RadioButton();
            grZor = new RadioButton();
            grpKullaniciBilgi.SuspendLayout();
            grpSeviye.SuspendLayout();
            SuspendLayout();
            // 
            // grpKullaniciBilgi
            // 
            grpKullaniciBilgi.Controls.Add(lblSoyadı);
            grpKullaniciBilgi.Controls.Add(lblAd);
            grpKullaniciBilgi.Controls.Add(txtSoyad);
            grpKullaniciBilgi.Controls.Add(txtAd);
            grpKullaniciBilgi.Location = new Point(47, 63);
            grpKullaniciBilgi.Name = "grpKullaniciBilgi";
            grpKullaniciBilgi.Size = new Size(353, 232);
            grpKullaniciBilgi.TabIndex = 0;
            grpKullaniciBilgi.TabStop = false;
            grpKullaniciBilgi.Text = "Kullanıcı Bilgileri";
            // 
            // btngiris
            // 
            btngiris.Location = new Point(180, 445);
            btngiris.Name = "btngiris";
            btngiris.Size = new Size(94, 29);
            btngiris.TabIndex = 1;
            btngiris.Text = "Giriş";
            btngiris.UseVisualStyleBackColor = true;
            btngiris.Click += btngiris_Click;
            // 
            // lblSoyadı
            // 
            lblSoyadı.AutoSize = true;
            lblSoyadı.Location = new Point(42, 147);
            lblSoyadı.Name = "lblSoyadı";
            lblSoyadı.Size = new Size(54, 20);
            lblSoyadı.TabIndex = 3;
            lblSoyadı.Text = "Soyadı";
            // 
            // lblAd
            // 
            lblAd.AutoSize = true;
            lblAd.Location = new Point(42, 87);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(32, 20);
            lblAd.TabIndex = 2;
            lblAd.Text = "Adı";
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(115, 140);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(125, 27);
            txtSoyad.TabIndex = 1;
            txtSoyad.TextChanged += txt_TextChanged;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(115, 84);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(125, 27);
            txtAd.TabIndex = 0;
            txtAd.Tag = "Z";
            txtAd.TextChanged += txt_TextChanged;
            // 
            // grpSeviye
            // 
            grpSeviye.Controls.Add(grZor);
            grpSeviye.Controls.Add(rdOrta);
            grpSeviye.Controls.Add(rdKolay);
            grpSeviye.Location = new Point(47, 301);
            grpSeviye.Name = "grpSeviye";
            grpSeviye.Size = new Size(353, 119);
            grpSeviye.TabIndex = 1;
            grpSeviye.TabStop = false;
            grpSeviye.Text = "Seviye Seçiniz";
            // 
            // rdKolay
            // 
            rdKolay.AutoSize = true;
            rdKolay.Location = new Point(42, 65);
            rdKolay.Name = "rdKolay";
            rdKolay.Size = new Size(67, 24);
            rdKolay.TabIndex = 0;
            rdKolay.TabStop = true;
            rdKolay.Text = "Kolay";
            rdKolay.UseVisualStyleBackColor = true;
            // 
            // rdOrta
            // 
            rdOrta.AutoSize = true;
            rdOrta.Location = new Point(133, 65);
            rdOrta.Name = "rdOrta";
            rdOrta.Size = new Size(59, 24);
            rdOrta.TabIndex = 1;
            rdOrta.TabStop = true;
            rdOrta.Text = "Orta";
            rdOrta.UseVisualStyleBackColor = true;
            // 
            // grZor
            // 
            grZor.AutoSize = true;
            grZor.Location = new Point(220, 65);
            grZor.Name = "grZor";
            grZor.Size = new Size(53, 24);
            grZor.TabIndex = 2;
            grZor.TabStop = true;
            grZor.Text = "Zor";
            grZor.UseVisualStyleBackColor = true;
            // 
            // frmGiris
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(474, 499);
            Controls.Add(btngiris);
            Controls.Add(grpSeviye);
            Controls.Add(grpKullaniciBilgi);
            Name = "frmGiris";
            Text = "frmGiris";
            grpKullaniciBilgi.ResumeLayout(false);
            grpKullaniciBilgi.PerformLayout();
            grpSeviye.ResumeLayout(false);
            grpSeviye.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpKullaniciBilgi;
        private Label lblSoyadı;
        private Label lblAd;
        private TextBox txtSoyad;
        private TextBox txtAd;
        private Button btngiris;
        private GroupBox grpSeviye;
        private RadioButton grZor;
        private RadioButton rdOrta;
        private RadioButton rdKolay;
    }
}