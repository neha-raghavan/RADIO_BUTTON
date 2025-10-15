using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RADIO_BUTTON
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
            {
                MessageBox.Show("You are selected : " + radioButton1.Text);
            }
           else if (radioButton2.Checked == true)
            {
                MessageBox.Show("You are selected : " + radioButton2.Text);
            }
            else  if (radioButton3.Checked == true)
            {
                MessageBox.Show("You are selected : " + radioButton3.Text);
            }
            else
            {
                MessageBox.Show("Please Select a Country");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (radioButton4.Checked == true)
            {
               groupBox1.BackColor=Color.Red;
            }
            else if (radioButton6.Checked == true)
            {
                groupBox1.BackColor = Color.Blue;
            }
            else if (radioButton7.Checked == true)
            {
                groupBox1.BackColor = Color.Yellow;
            }
            else
            {
                MessageBox.Show("Please Select a Color");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (radioButton5.Checked == true)
            {
               this.BackColor=System.Drawing.Color.Orange;
            }
            else if (radioButton8.Checked == true)
            {
                this.BackColor = System.Drawing.Color.Purple;
            }
            else if (radioButton9.Checked == true)
            {
                this.BackColor = System.Drawing.Color.Brown;
            }
            else
            {
                MessageBox.Show("Please Select a Color");
            }
        }
    }
}
