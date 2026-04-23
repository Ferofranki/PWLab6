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
    public partial class FormUstawienia : Form
    {
        public FormUstawienia()
        {
            InitializeComponent();
        }

        private void btnZapisz_Click(object sender, EventArgs e)
        {
            GameSettings.PlanszaX = (int)numX.Value;
            GameSettings.PlanszaY = (int)numY.Value;
            GameSettings.LiczbaHyrax = (int)numHyraxy.Value;
            GameSettings.LiczbaSzopow = (int)numSzopy.Value;
            GameSettings.LiczbaKrokodyli = (int)numKrokodyle.Value;
            GameSettings.CzasGry = (int)numCzas.Value;
            this.Close();
        }
    }
}
