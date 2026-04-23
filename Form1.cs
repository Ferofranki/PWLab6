using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PWLab6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }



        private void btnStart_Click_1(object sender, EventArgs e)
        {
            FormGra gra = new FormGra();
            gra.ShowDialog();
        }

        private void btnUstawienia_Click(object sender, EventArgs e)
        {
            FormUstawienia ustawienia = new FormUstawienia();
            ustawienia.ShowDialog();
        }

        private void btnKoniec_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnWyniki_Click(object sender, EventArgs e)
        {
            FormWyniki wyniki = new FormWyniki();
            wyniki.ShowDialog();
        }
    }
}
