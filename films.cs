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
    public partial class films : Form
    {
        public films()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(26,26,26);
            this.Width = 700;
            this.Height = 500;
            this.Left = 50;
            this.Top = 50;
            this.Enabled = true;
        }


        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            label1.Text = "LÜTFEN FİLM SEÇİNİZ";
        }


        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                labelsonuc.Text = $"Seçilen Film: {listBox1.SelectedItem}\n Seçilen Tarih: {dateTimePicker1.Value.ToString("dd/MM/yy")}\n Seçilen Seans: {listBox2.SelectedItem}";
                
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (labelsonuc.Text != "BİLETİNİZİN SON HALİ")
            {
                ödeme odm = new ödeme();
                this.Hide();
                odm.ShowDialog();
                this.Show();
            }
            else
            {
                MessageBox.Show("LÜTFEN BİLGİLERİ SEÇİNİZ.");
            }


        }
    }
}
