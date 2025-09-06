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
    public partial class ödeme : Form
    {
        public ödeme()
        {
            InitializeComponent();
        }

        private void ödeme_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(26,26,26);
            this.Width = 700;
            this.Height = 500;
            this.Left = 50;
            this.Top = 50;
            this.Enabled = true;
        }

        private void button58_Click(object sender, EventArgs e)
        {
            if (button58.BackColor == Color.Red)
            {
                button58.BackColor = Color.White;
            }
            else
            {
                button58.BackColor = Color.Red;
            }
        }

        private void button60_Click(object sender, EventArgs e)
        {
            if (button60.BackColor == Color.Red)
            {
                button60.BackColor = Color.White;
            }
            else
            {
                button60.BackColor = Color.Red;
            }
        }

        private void button61_Click(object sender, EventArgs e)
        {
            if (button61.BackColor == Color.Red)
            {
                button61.BackColor = Color.White;
            }
            else
            {
                button61.BackColor = Color.Red;
            }
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void button62_Click(object sender, EventArgs e)
        {
            Son sonsyf = new Son();
            sonsyf.Show();
        }

        CheckBox lastChecked;
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
                CheckBox activeCheckBox = sender as CheckBox;
                if (activeCheckBox != lastChecked && lastChecked != null) lastChecked.Checked = false;
                lastChecked = activeCheckBox.Checked ? activeCheckBox : null;
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox activeCheckBox = sender as CheckBox;
            if (activeCheckBox != lastChecked && lastChecked != null) lastChecked.Checked = false;
            lastChecked = activeCheckBox.Checked ? activeCheckBox : null;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (button8.BackColor == Color.White)
            {
                button8.BackColor = Color.Red;
            }
            else
            {
                button8.BackColor = Color.White;
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (button1.BackColor == Color.White)
            {
                button1.BackColor = Color.Red;
            }
            else
            {
                button1.BackColor = Color.White;
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (button11.BackColor == Color.Red)
            {
                button11.BackColor = Color.White;
            }
            else
            {
                button11.BackColor = Color.Red;
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (button10.BackColor == Color.Red)
            {
                button10.BackColor = Color.White;
            }
            else
            {
                button10.BackColor = Color.Red;
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (button9.BackColor == Color.Red)
            {
                button9.BackColor = Color.White;
            }
            else
            {
                button9.BackColor = Color.Red;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (button2.BackColor == Color.Red)
            {
                button2.BackColor = Color.White;
            }
            else
            {
                button2.BackColor = Color.Red;
            }
        }

        private void button37_Click(object sender, EventArgs e)
        {
            if (button37.BackColor == Color.Red)
            {
                button37.BackColor = Color.White;
            }
            else
            {
                button37.BackColor = Color.Red;
            }
        }

        private void button50_Click(object sender, EventArgs e)
        {
            if (button50.BackColor == Color.Red)
            {
                button50.BackColor = Color.White;
            }
            else
            {
                button50.BackColor = Color.Red;
            }
        }

        private void button19_Click(object sender, EventArgs e)
        {
            if (button19.BackColor == Color.Red)
            {
                button19.BackColor = Color.White;
            }
            else
            {
                button19.BackColor = Color.Red;
            }
        }

        private void button18_Click(object sender, EventArgs e)
        {
            if (button18.BackColor == Color.Red)
            {
                button18.BackColor = Color.White;
            }
            else
            {
                button18.BackColor = Color.Red;
            }
        }

        private void button17_Click(object sender, EventArgs e)
        {
            if (button17.BackColor == Color.Red)
            {
                button17.BackColor = Color.White;
            }
            else
            {
                button17.BackColor = Color.Red;
            }
        }

        private void button16_Click(object sender, EventArgs e)
        {
            if (button16.BackColor == Color.Red)
            {
                button16.BackColor = Color.White;
            }
            else
            {
                button16.BackColor = Color.Red;
            }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            if (button15.BackColor == Color.Red)
            {
                button15.BackColor = Color.White;
            }
            else
            {
                button15.BackColor = Color.Red;
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            if (button14.BackColor == Color.Red)
            {
                button14.BackColor = Color.White;
            }
            else
            {
                button14.BackColor = Color.Red;
            }
        }

        private void button42_Click(object sender, EventArgs e)
        {
            if (button42.BackColor == Color.Red)
            {
                button42.BackColor = Color.White;
            }
            else
            {
                button42.BackColor = Color.Red;
            }
        }

        private void button67_Click(object sender, EventArgs e)
        {
            if (button67.BackColor == Color.Red)
            {
                button67.BackColor = Color.White;
            }
            else
            {
                button67.BackColor = Color.Red;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (button5.BackColor == Color.Red)
            {
                button5.BackColor = Color.White;
            }
            else
            {
                button5.BackColor = Color.Red;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (button4.BackColor == Color.Red)
            {
                button4.BackColor = Color.White;
            }
            else
            {
                button4.BackColor = Color.Red;
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (button6.BackColor == Color.Red)
            {
                button6.BackColor = Color.White;
            }
            else
            {
                button6.BackColor = Color.Red;
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (button7.BackColor == Color.Red)
            {
                button7.BackColor = Color.White;
            }
            else
            {
                button7.BackColor = Color.Red;
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            if (button12.BackColor == Color.Red)
            {
                button12.BackColor = Color.White;
            }
            else
            {
                button12.BackColor = Color.Red;
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            if (button13.BackColor == Color.Red)
            {
                button13.BackColor = Color.White;
            }
            else
            {
                button13.BackColor = Color.Red;
            }
        }

        private void button41_Click(object sender, EventArgs e)
        {
            if (button41.BackColor == Color.Red)
            {
                button41.BackColor = Color.White;
            }
            else
            {
                button41.BackColor = Color.Red;
            }
        }

        private void button66_Click(object sender, EventArgs e)
        {
            if (button66.BackColor == Color.Red)
            {
                button66.BackColor = Color.White;
            }
            else
            {
                button66.BackColor = Color.Red;
            }
        }

        private void button31_Click(object sender, EventArgs e)
        {
            if (button31.BackColor == Color.Red)
            {
                button31.BackColor = Color.White;
            }
            else
            {
                button31.BackColor = Color.Red;
            }
        }

        private void button30_Click(object sender, EventArgs e)
        {
            if (button30.BackColor == Color.Red)
            {
                button30.BackColor = Color.White;
            }
            else
            {
                button30.BackColor = Color.Red;
            }
        }

        private void button29_Click(object sender, EventArgs e)
        {
            if (button29.BackColor == Color.Red)
            {
                button29.BackColor = Color.White;
            }
            else
            {
                button29.BackColor = Color.Red;
            }
        }

        private void button28_Click(object sender, EventArgs e)
        {
            if (button28.BackColor == Color.Red)
            {
                button28.BackColor = Color.White;
            }
            else
            {
                button28.BackColor = Color.Red;
            }
        }

        private void button27_Click(object sender, EventArgs e)
        {
            if (button27.BackColor == Color.Red)
            {
                button27.BackColor = Color.White;
            }
            else
            {
                button27.BackColor = Color.Red;
            }
        }

        private void button26_Click(object sender, EventArgs e)
        {
            if (button26.BackColor == Color.Red)
            {
                button26.BackColor = Color.White;
            }
            else
            {
                button26.BackColor = Color.Red;
            }
        }

        private void button40_Click(object sender, EventArgs e)
        {
            if (button40.BackColor == Color.Red)
            {
                button40.BackColor = Color.White;
            }
            else
            {
                button40.BackColor = Color.Red;
            }
        }

        private void button65_Click(object sender, EventArgs e)
        {
            if (button65.BackColor == Color.Red)
            {
                button65.BackColor = Color.White;
            }
            else
            {
                button65.BackColor = Color.Red;
            }
        }

        private void button25_Click(object sender, EventArgs e)
        {
            if (button25.BackColor == Color.Red)
            {
                button25.BackColor = Color.White;
            }
            else
            {
                button25.BackColor = Color.Red;
            }
        }

        private void button24_Click(object sender, EventArgs e)
        {
            if (button24.BackColor == Color.Red)
            {
                button24.BackColor = Color.White;
            }
            else
            {
                button24.BackColor = Color.Red;
            }
        }

        private void button23_Click(object sender, EventArgs e)
        {
            if (button23.BackColor == Color.Red)
            {
                button23.BackColor = Color.White;
            }
            else
            {
                button23.BackColor = Color.Red;
            }
        }

        private void button22_Click(object sender, EventArgs e)
        {
            if (button22.BackColor == Color.Red)
            {
                button22.BackColor = Color.White;
            }
            else
            {
                button22.BackColor = Color.Red;
            }
        }

        private void button21_Click(object sender, EventArgs e)
        {
            if (button21.BackColor == Color.Red)
            {
                button21.BackColor = Color.White;
            }
            else
            {
                button21.BackColor = Color.Red;
            }
        }

        private void button20_Click(object sender, EventArgs e)
        {
            if (button20.BackColor == Color.Red)
            {
                button20.BackColor = Color.White;
            }
            else
            {
                button20.BackColor = Color.Red;
            }
        }

        private void button39_Click(object sender, EventArgs e)
        {
            if (button39.BackColor == Color.Red)
            {
                button39.BackColor = Color.White;
            }
            else
            {
                button39.BackColor = Color.Red;
            }
        }

        private void button35_Click(object sender, EventArgs e)
        {
            if (button35.BackColor == Color.Red)
            {
                button35.BackColor = Color.White;
            }
            else
            {
                button35.BackColor = Color.Red;
            }
        }

        private void button34_Click(object sender, EventArgs e)
        {
            if (button34.BackColor == Color.Red)
            {
                button34.BackColor = Color.White;
            }
            else
            {
                button34.BackColor = Color.Red;
            }
        }

        private void button33_Click(object sender, EventArgs e)
        {
            if (button33.BackColor == Color.Red)
            {
                button33.BackColor = Color.White;
            }
            else
            {
                button33.BackColor = Color.Red;
            }
        }

        private void button32_Click(object sender, EventArgs e)
        {
            if (button32.BackColor == Color.Red)
            {
                button32.BackColor = Color.White;
            }
            else
            {
                button32.BackColor = Color.Red;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (button3.BackColor == Color.Red)
            {
                button3.BackColor = Color.White;
            }
            else
            {
                button3.BackColor = Color.Red;
            }
        }

        private void button36_Click(object sender, EventArgs e)
        {
            if (button36.BackColor == Color.Red)
            {
                button36.BackColor = Color.White;
            }
            else
            {
                button36.BackColor = Color.Red;
            }
        }

        private void button38_Click(object sender, EventArgs e)
        {
            if (button38.BackColor == Color.Red)
            {
                button38.BackColor = Color.White;
            }
            else
            {
                button38.BackColor = Color.Red;
            }
        }

        private void button59_Click(object sender, EventArgs e)
        {
            if (button59.BackColor == Color.Red)
            {
                button59.BackColor = Color.White;
            }
            else
            {
                button59.BackColor = Color.Red;
            }
        }

        private void button43_Click(object sender, EventArgs e)
        {
            if (button43.BackColor == Color.Red)
            {
                button43.BackColor = Color.White;
            }
            else
            {
                button43.BackColor = Color.Red;
            }
        }

        private void button44_Click(object sender, EventArgs e)
        {
            if (button44.BackColor == Color.Red)
            {
                button44.BackColor = Color.White;
            }
            else
            {
                button44.BackColor = Color.Red;
            }
        }

        private void button45_Click(object sender, EventArgs e)
        {
            if (button45.BackColor == Color.Red)
            {
                button45.BackColor = Color.White;
            }
            else
            {
                button45.BackColor = Color.Red;
            }
        }

        private void button46_Click(object sender, EventArgs e)
        {
            if (button46.BackColor == Color.Red)
            {
                button46.BackColor = Color.White;
            }
            else
            {
                button46.BackColor = Color.Red;
            }
        }

        private void button47_Click(object sender, EventArgs e)
        {
            if (button47.BackColor == Color.Red)
            {
                button47.BackColor = Color.White;
            }
            else
            {
                button47.BackColor = Color.Red;
            }
        }

        private void button48_Click(object sender, EventArgs e)
        {
            if (button48.BackColor == Color.Red)
            {
                button48.BackColor = Color.White;
            }
            else
            {
                button48.BackColor = Color.Red;
            }
        }

        private void button49_Click(object sender, EventArgs e)
        {
            if (button49.BackColor == Color.Red)
            {
                button49.BackColor = Color.White;
            }
            else
            {
                button49.BackColor = Color.Red;
            }
        }

        private void button51_Click(object sender, EventArgs e)
        {
            if (button51.BackColor == Color.Red)
            {
                button51.BackColor = Color.White;
            }
            else
            {
                button51.BackColor = Color.Red;
            }
        }

        private void button52_Click(object sender, EventArgs e)
        {
            if (button52.BackColor == Color.Red)
            {
                button52.BackColor = Color.White;
            }
            else
            {
                button52.BackColor = Color.Red;
            }
        }

        private void button53_Click(object sender, EventArgs e)
        {
            if (button53.BackColor == Color.Red)
            {
                button53.BackColor = Color.White;
            }
            else
            {
                button53.BackColor = Color.Red;
            }
        }

        private void button54_Click(object sender, EventArgs e)
        {
            if (button54.BackColor == Color.Red)
            {
                button54.BackColor = Color.White;
            }
            else
            {
                button54.BackColor = Color.Red;
            }
        }

        private void button55_Click(object sender, EventArgs e)
        {
            if (button55.BackColor == Color.Red)
            {
                button55.BackColor = Color.White;
            }
            else
            {
                button55.BackColor = Color.Red;
            }
        }

        private void button56_Click(object sender, EventArgs e)
        {
            if (button56.BackColor == Color.Red)
            {
                button56.BackColor = Color.White;
            }
            else
            {
                button56.BackColor = Color.Red;
            }
        }

        private void button57_Click(object sender, EventArgs e)
        {
            if (button57.BackColor == Color.Red)
            {
                button57.BackColor = Color.White;
            }
            else
            {
                button57.BackColor = Color.Red;
            }
        }
    }
}

