using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace myapp01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_Click(object sender, EventArgs e)
        {
          ///  string nombre = txtNombre.Text;
           // MessageBox.Show("el nombre es " + nombre);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            int a, b = 0;
            a = int.Parse(txt1.Text);
            b = int.Parse(txt2.Text);
            MessageBox.Show("la suma es: " + (a + b).ToString());
            //int c = a + b;
            txt3.Text = (a + b).ToString();


        }

        private void btn2_Click(object sender, EventArgs e)
        {
            txt1.Clear();
            txt2.Clear();
            txt3.Clear();
            
        }
    }
}
