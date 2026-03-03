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
    public partial class Blazer : Form


    {
        private String product = "Aline";
        private String proPrice = "210";
        private String quantity1 = "1";


        public Blazer()
        {
            InitializeComponent();
            counter[0] = 1;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            this.Hide();
            Women wn1 = new Women();
            wn1.Show();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            Button twitter = new Button();
           

            // Add to form
            Controls.Add(twitter);
            MessageBox.Show("Twitter button clicked!");

        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {

        }

       private void label1_Click(object sender, EventArgs e)
        {

        }

       /*private void label16_Click(object sender, EventArgs e)
        {
            this.Hide();
            RedBlazer redBlazer = new RedBlazer();
            redBlazer.Show();
        }

        private void label15_Click(object sender, EventArgs e)
       {
           this.Hide();
           SkyBlueBlazer sk=new SkyBlueBlazer();
            sk.Show();
        }*/

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void txtred_Click(object sender, EventArgs e)
        {
            this.Hide();
            RedBlazer redBlazer = new RedBlazer();
            redBlazer.Show();
        }

        private void txtSkyBlueBlazer_Click(object sender, EventArgs e)
        {
            this.Hide();
            SkyBlueBlazer skyBlue=new SkyBlueBlazer();
            skyBlue.Show();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Hide();
            ALINE aLINE = new ALINE();  
            aLINE.Show();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            this.Hide() ;
            Gown gown = new Gown();
            gown.Show();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {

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

        private void label14_Click(object sender, EventArgs e)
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

        private void button4_Click_1(object sender, EventArgs e)
        {

            if (counter[0] > 0)
            {
                counter[0]--;
            }
            label1.Text = counter[0].ToString();
        }

        private void label1_Click_1(object sender, EventArgs e)
        {
            label1.Text = counter[0].ToString();


        }
    }
}
