using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Taylor
{
    public partial class ALINE : Form

    {
        private String product = "Aline";
        private String price = "210";
        private String quantity = "1";
        public ALINE()
        {
            InitializeComponent();
            counter[0] = 1;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Blazer blazer = new Blazer();
            blazer.Show();
        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void txtgreenAline_Click(object sender, EventArgs e)
        {
            this.Hide();
            GreenAline g1 = new GreenAline();
            g1.Show();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Gown gown = new Gown();
            gown.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Women wn1 = new Women(); 
            wn1.Show();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form1 = new Form1();
            form1.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Shipping shipping = new Shipping(product, price, counter[0]);

            shipping.Show();
            this.Hide();
        }
        int[] counter = new int[1];
        //public string product;

        private void button5_Click(object sender, EventArgs e)
        {
            counter[0]++;
            label1.Text = counter[0].ToString();
        }

        private void label1_Click_1(object sender, EventArgs e)
        {
            label1.Text = counter[0].ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {

            if (counter[0] > 0)
            {
                counter[0]--;
            }
            label1.Text = counter[0].ToString();
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }
    }
}
