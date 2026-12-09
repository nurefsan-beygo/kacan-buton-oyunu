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
    public partial class frmBaslangic : Form
    {
        public frmBaslangic()
        {
            InitializeComponent();  
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var frm = new frmAcilan(this);
            frm.Show();  //show event'ı frmAcilan formu göstermek için açıldığında tetiklenir.


        }
    }
}
