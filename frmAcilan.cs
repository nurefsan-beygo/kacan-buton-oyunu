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
    public partial class frmAcilan : Form
    {
        frmBaslangic gelenreferans;
        public frmAcilan(frmBaslangic gelenreferans)
        {
            InitializeComponent();
            this.gelenreferans = gelenreferans;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //gelenreferans.Text = txtBaslik.Text;
            Application.OpenForms["frmBaslangic"].Text = txtBaslik.Text;

            //uygulamada açık olan tüm formların referanslarına open form ile ulaşabiliriliz. 
        }
    }
}
