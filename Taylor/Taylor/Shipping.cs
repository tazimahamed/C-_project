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

    public partial class Shipping : Form
    {
        private string name;
        private string price;
        private int quantity;
        public Shipping(string name, string price, int quantity)
        {
             InitializeComponent();
             this.name = name;
             this.price = price;
             this.quantity = quantity;
           
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Shipping_Load(object sender, EventArgs e)
        {
            /*label22.Text = name;
             label21.Text = "$" + price;
             label16.Text = quantity.ToString();
             label20.Text = "$" + price + " X " + quantity.ToString();

             if (float.TryParse(price, out float priceValue))
             {
                 float vat = (priceValue * quantity) * 0.05f;
                 label18.Text = $"{vat} (5%)";

                 float sub = (priceValue * quantity) + vat;
                 label17.Text = "$" + sub.ToString();
             }
             else
             {
                 MessageBox.Show("Invalid price format!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
             }*/


            label22.Text = name;
            label21.Text = "$" + price;
            label16.Text = quantity.ToString();
            label20.Text = "$" + price + " X " + quantity.ToString();

            float priceValue;
            if (float.TryParse(price, out priceValue))
            {
                float vat = (priceValue * quantity) * 0.05f;
                label18.Text = $"{vat}" + "(5%)";

                float subValue;
                if (float.TryParse(price, out subValue))
                {
                    float sub = (subValue * quantity) + vat;
                    label17.Text = "$" + $"{sub}";
                }
            }



        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label30_Click(object sender, EventArgs e)
        {

        }

        private void label29_Click(object sender, EventArgs e)
        {

        }

        private void label28_Click(object sender, EventArgs e)
        {

        }

        private void label27_Click(object sender, EventArgs e)
        {

        }

        private void label25_Click(object sender, EventArgs e)
        {

        }

        private void label23_Click(object sender, EventArgs e)
        {

        }

        private void label22_Click(object sender, EventArgs e)
        {

        }

        private void label21_Click(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void label26_Click(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
           /* label22.Text = name;
            label21.Text = "$" + price;
            label16.Text = quantity.ToString();
            label20.Text = "$" + price + " X " + quantity.ToString();

            if (float.TryParse(price, out float priceValue))
            {
                float vat = (priceValue * quantity) * 0.05f;
                label18.Text = $"{vat} (5%)";

                float sub = (priceValue * quantity) + vat;
                label17.Text = "$" + sub.ToString();
            }
            else
            {
                MessageBox.Show("Invalid price format!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }*/

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
