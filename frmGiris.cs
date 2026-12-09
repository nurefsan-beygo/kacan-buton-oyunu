using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sube2.HelloWindowsApp
{
    public partial class frmGiris : Form
    {
        public frmGiris()
        {
            InitializeComponent();
        }

        private void lblAd_TextChanged(object sender, EventArgs e)
        {
            Application.OpenForms["frmKacanButon"].Text = lblAd.Text; //uygulamada açık olan tüm formların referanslarına open form ile ulaşabiliriliz.
        }

        private void btngiris_Click(object sender, EventArgs e)
        {
            if (!BoslukVarMi())
            {
                var frm = new frmKacanButon(txtAd.Text, txtSoyad.Text);
                frm.Show();
            }

            if (rdKolay == null && rdOrta == null && grZor == null)
            {
                MessageBox.Show("Seviye Seçiniz!");
                return;
            }
            else if(rdKolay.Checked)
            {
                frmKacanButon.Size=new Size(800, 600);
            }
            else if(rdOrta.Checked)
            {
                frmKacanButon.Size = new Size(1000, 800);
            }
            else if(rdZor.Checked)
            {
                frm.Size = new Size(1200, 1000);
            }




            bool BoslukVarMi()
        {
            bool sonuc = false;
            foreach (Control item in this.Controls["grpKullaniciBilgi"].Controls)  //form üzerindeki tüm kontrolleri dolaşır.
            {
                if (item is TextBox && item.Tag != null && item.Tag.ToString() == "Z")  //kontrol tipi textbox ve texti boş ise
                {
                    //kontrolün tag özelliği Z ise (null kontrolü yaptık bu kontrol çok önemli!!)

                    item.BackColor = Color.Red;  //
                    MessageBox.Show("Tüm Alanlar Zorunludur!");
                    sonuc = true;
                    //return ile btngiris_Click metodundan çıkıyoruz. yani form açılmayacak.
                }
            }
            return sonuc;
        }
        }

        //if (txtAd.Text == String.Empty && txtSoyad.Text == String.Empty)
        //{
        //    MessageBox.Show("Tüm Alanlar Zorunludur!");
        //    return;

        //}


        private void txt_TextChanged(object sender, EventArgs e)
        {
            TextBox txt = (TextBox)sender;  //sender parametresi ile hangi textbox'ın değiştiğini buluyoruz. sender object tipinde olduğu için TextBox tipine cast ediyoruz.
            txt.BackColor = Color.White;  //textbox'ın arka plan rengini beyaz yapıyoruz. yani kullanıcı textbox'a yazı yazdığında textbox'ın arka plan rengi beyaz olacak.
            if (txt.Text == String.Empty)  //textbox'ın texti boş ise
            {
                txt.BackColor = Color.Red;  //textbox'ın arka plan rengini kırmızı yapıyoruz. yani kullanıcı textbox'a yazı yazmadığında textbox'ın arka plan rengi kırmızı olacak.
            }
        }

 
        //tag object tipinde veri tutar.
        //item is TextBox: item kontrolü TextBox tipinde mi? true false döner.
        //item.Tag != null: item kontrolünün Tag özelliği null değil mi? true false döner.
        //item.Tag.ToString() == "Z": item kontrolünün Tag özelliği "Z" stringine eşit mi? true false döner.
        //if (item is TextBox && item.Tag != null && item.Tag.ToString() == "Z") : item kontrolü TextBox tipinde ve Tag özelliği null değil ve Tag özelliği "Z" stringine eşit mi? true false döner.

    }
}
