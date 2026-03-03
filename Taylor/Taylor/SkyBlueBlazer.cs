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
    public partial class SkyBlueBlazer : Form
    {
        private String product = "Aline";
        private String proPrice = "210";
        private String quantity1 = "1";

        public SkyBlueBlazer()
        {
            InitializeComponent();
            counter[0] = 1;
        }

        private void txtRedBlazer_Click(object sender, EventArgs e)
        {
            this.Hide();
            RedBlazer redBlazer = new RedBlazer();
            redBlazer.Show();
        }

        private void txtBlackblazer_Click(object sender, EventArgs e)
        {
            this.Hide();
            Blazer blackblazer = new Blazer();
            blackblazer.Show();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Hide();
            ALINE aLINE = new ALINE();
            aLINE.Show();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Gown gown = new Gown();
            gown.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form1 = new Form1();
            form1.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Blazer blazer = new Blazer();
            blazer.Show();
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

        private void label1_Click(object sender, EventArgs e)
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
    }
}
