using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BT_TuanMot
{
    public partial class PT2 : Form
    {
        public PT2()
        {
            InitializeComponent();
        }

        private void Giai_PTHAI_Click(object sender, EventArgs e)
        {
            try
            {
                double a = double.Parse(txtA.Text);
                double b = double.Parse(txtB.Text);
                double c = double.Parse(txtC.Text);

                PTBac2 pt = new PTBac2(a, b, c);

                txtKQ.Text = pt.Giai();
            }
            catch
            {
                MessageBox.Show("Vui long nhap so hop le");
            }
        }

    }
}
