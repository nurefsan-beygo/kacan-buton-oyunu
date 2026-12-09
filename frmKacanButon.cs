using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Sube2.HelloWindowsApp
{
    public partial class frmKacanButon : Form
    {
        int sayac = 0;
        public string gelenAdSoyad; 

        public frmKacanButon(string ad, string soyad)
        {
            InitializeComponent();
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            Random rnd = new Random();
            int x = rnd.Next(this.ClientSize.Width - button1.Width - pnlBilgi.Width);  //buton ekrandan taşmasın diye button1.Width genişlğini çıkartıyoruz.
            int y = rnd.Next(this.ClientSize.Height - button1.Height);  //buton ekrandan taşmasın diye button1.Height yüksekliğini çıkartıyoruz.
            button1.Location = new Point(x, y);
            this.Text = $"X:{x} Y:{y}";
            sayac++;
            lblSkor.Text = sayac.ToString();
            //lblSkor.Text = $"Skor: {sayac}";  //copilotun yazdığı bu.

        }

        private void frmKacanButon_SizeChanged(object sender, EventArgs e)
        {
            pnlBilgi.Location = new Point(this.ClientSize.Width - pnlBilgi.Width, 0);  //pnlBilgi panelini formun sağ üst köşesine sabitlemek için.
            pnlBilgi.Height = this.ClientSize.Height;  //pnlBilgi panelinin yüksekliğini formun yüksekliğine eşitlemek için.
        }

        private void frmKacanButon_Load(object sender, EventArgs e)
        {
            lblOyuncuBilgisi.Text = "Oyuncu: " + gelenAdSoyad; //gelenAdSoyad değişkenini lblOyuncuBilgisi labeline yazdırmak için. 
        }  

    }
}
//butonun yüksekliğini ve genişliğini çıkartmamız gerek ( ) çünkü koordinatlar sol üst köşesini baz alıyor ve sayfanın altında kalıyor göremiyoruz.
//ClientSize : formun çerçevesi için kullanılır. araştır. bunu bir daha dene !
//DPI: dats per inc demek. dpi ne kadar yüksekse çözünürlük o kadar yüksektir. 
//inç: bir ölçü birimidir. 1 inç = 2.54 cm
//AutoSize: otomatik boyutlandırma demek. AutoSize özelliği true ise, kontrolün boyutu içeriğine göre otomatik olarak ayarlanır. false ise, kontrolün boyutu manuel olarak ayarlanır.

