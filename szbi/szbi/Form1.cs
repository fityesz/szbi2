using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace szbi
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private void aToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            tizenegyA tizenegy = new tizenegyA();
            tizenegy.Show();
            this.Hide();
        }

        private void bToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tizenegyB tizenegyb = new tizenegyB();
            tizenegyb.Show();
            this.Hide();
        }

        private void aToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            tizenketA tizenketa = new tizenketA();
            tizenketa.Show();
            this.Hide();
        }
    }
}
