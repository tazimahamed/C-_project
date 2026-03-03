using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Taylor
{
    public partial class RedGown : Form
    {
        private String product = "Aline";
        private String proPrice = "210";
        private String quantity1 = "1";

        public RedGown()
        {
            InitializeComponent();
            counter[0] = 1;
        }

        private void txtgreengown_Click(object sender, EventArgs e)
        {
            this.Hide();
            GreenGown gown = new GreenGown();
            gown.Show();
        }

        private void txtredgown_Click(object sender, EventArgs e)
        {

        }

        private void txtblackgown_Click(object sender, EventArgs e)
        {
            this.Hide();
            Gown gown = new Gown();
            gown.Show();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Blazer blazer = new Blazer();
            blazer.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form1 = new Form1();
            form1.Show();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            this.Hide();
            BALLGOWN gown = new BALLGOWN();
            gown.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Gown g=new Gown();
            g.Show();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Shipping shipping = new Shipping();
            shipping.Show();
            this.Hide();

            


        }
        int[] counter = new int[1];

        private void button5_Click(object sender, EventArgs e)
        {
            counter[0]++;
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

        private void label1_Click(object sender, EventArgs e)
        {

            label1.Text = counter[0].ToString();



        }
    }
}
