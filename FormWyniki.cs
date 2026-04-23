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
    public partial class FormWyniki : Form
    {
        public FormWyniki()
        {
            InitializeComponent();
        }

        private void FormWyniki_Load(object sender, EventArgs e)
        {
            listBoxWyniki.Items.Clear(); // Czyścimy listę na starcie

            if (GameSettings.ListaWynikow.Count == 0)
            {
                listBoxWyniki.Items.Add("Brak wyników. Zagraj, aby zdobyć pierwszy!");
            }
            else
            {
                  foreach (string wynik in GameSettings.ListaWynikow)
                {
                    listBoxWyniki.Items.Add(wynik);
                }
            }
        }
    }
}
