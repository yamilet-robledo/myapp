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
        bool save = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_Click(object sender, EventArgs e)
        {
            //string nombre = txtNombre.Text;
            //MessageBox.Show("el nombre es " + nombre);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //  DialogResult ds;
            //  ds = ofpabrir.ShowDialog();

            if (opfabrir.ShowDialog() == DialogResult.OK)
            {
                a.LoadFile(opfabrir.FileName, RichTextBoxStreamType.PlainText);
            }
        }

        private void guardarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (save == false)
            {
                if (sfdguardar.ShowDialog() == DialogResult.OK)
                {
                    save = true;
                }
            }
        }
    }
}