using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sinema
{
    public partial class Son : Form
    {
        public Son()
        {
            InitializeComponent();
        }

        private void Son_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(26,26,26);
            this.Width = 700;
            this.Height = 500;
            this.Left = 50;
            this.Top = 50;
            this.Enabled = true;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("ÖDEMENİZ ALINMIŞTIR.");
        }
    }
}
