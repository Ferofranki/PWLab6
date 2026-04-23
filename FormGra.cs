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
    public partial class FormGra : Form
    {
        private int pozostalyCzas;
        private int zdobytePunkty = 0;
        private Random rnd = new Random();
        private List<Button> wszystkiePrzyciski = new List<Button>();

        public FormGra()
        {
            InitializeComponent();
            timerCzas.Tick += timerCzas_Tick;
            timerPojawianie.Tick += timerPojawianie_Tick;
            timerZnikanie.Tick += timerZnikanie_Tick;

            PrzygotujPlansze();
            RozpocznijGre();
            PrzygotujPlansze();
            RozpocznijGre();
        }

        private void PrzygotujPlansze()
        {
            tableLayoutPanelPlansza.RowCount = GameSettings.PlanszaY;
            tableLayoutPanelPlansza.ColumnCount = GameSettings.PlanszaX;
            tableLayoutPanelPlansza.Controls.Clear();
            tableLayoutPanelPlansza.RowStyles.Clear();
            tableLayoutPanelPlansza.ColumnStyles.Clear();

            for (int i = 0; i < GameSettings.PlanszaX; i++)
                tableLayoutPanelPlansza.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / GameSettings.PlanszaX));
            for (int i = 0; i < GameSettings.PlanszaY; i++)
                tableLayoutPanelPlansza.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / GameSettings.PlanszaY));

            for (int row = 0; row < GameSettings.PlanszaY; row++)
            {
                for (int col = 0; col < GameSettings.PlanszaX; col++)
                {
                    Button btn = new Button();
                    btn.Dock = DockStyle.Fill;

                    
                    btn.BackgroundImageLayout = ImageLayout.Zoom;
                    btn.BackgroundImage = Properties.Resources.smietnik;

                    btn.Tag = "puste";
                    btn.Click += Przycisk_Click;

                    tableLayoutPanelPlansza.Controls.Add(btn, col, row);
                    wszystkiePrzyciski.Add(btn);
                }
            }
        }

        private void RozpocznijGre()
        {
            pozostalyCzas = GameSettings.CzasGry;
            lblCzas.Text = $"Czas: {pozostalyCzas} s";

            timerCzas.Start();
            timerPojawianie.Start();
        }

       
        private void timerCzas_Tick(object sender, EventArgs e)
        {
            pozostalyCzas--;
            lblCzas.Text = $"Czas: {pozostalyCzas} s";

            if (pozostalyCzas <= 0)
            {
                KoniecGry("Czas minął! Nie złapałeś wszystkich.");
            }
        }

        
        private void timerPojawianie_Tick(object sender, EventArgs e)
        {
            WyczyscPlansze(); 
            
            RozstawZwierze(GameSettings.LiczbaHyrax, Properties.Resources.hyraxa, "hyraxa");
            RozstawZwierze(GameSettings.LiczbaSzopow, Properties.Resources.szop, "szop");
            RozstawZwierze(GameSettings.LiczbaKrokodyli, Properties.Resources.krokodyl, "krokodyl");

            timerZnikanie.Start(); 
        }

       
        private void timerZnikanie_Tick(object sender, EventArgs e)
        {
            timerZnikanie.Stop();
            WyczyscPlansze();
        }

        private void WyczyscPlansze()
        {
            foreach (var btn in wszystkiePrzyciski)
            {
                btn.BackgroundImage = Properties.Resources.smietnik;
                btn.Tag = "puste";
            }
        }

        private void RozstawZwierze(int ilosc, Image obrazek, string tag)
        {
            int wstawiono = 0;
            while (wstawiono < ilosc)
            {
                int losowyIndex = rnd.Next(wszystkiePrzyciski.Count);
                Button btn = wszystkiePrzyciski[losowyIndex];

                if (btn.Tag.ToString() == "puste")
                {
                   
                    btn.BackgroundImage = obrazek;
                    btn.Tag = tag;
                    wstawiono++;
                }
            }
        }


        private void Przycisk_Click(object sender, EventArgs e)
        {
            Button klikniety = sender as Button;
            string typ = klikniety.Tag.ToString();

            if (typ == "hyraxa")
            {
                zdobytePunkty++;
                klikniety.Tag = "puste";
                klikniety.BackgroundImage = Properties.Resources.smietnik;

                
                if (zdobytePunkty >= GameSettings.LiczbaHyrax)
                {
                    KoniecGry("Wygrana! Złapałeś wszystkie Hyraxy!", true);
                }
            }
            else if (typ == "szop")
            {
                zdobytePunkty--;
            }
            else if (typ == "krokodyl")
            {
                KoniecGry("Przegrana! Zjadł Cię krokodyl.");
            }
        }

       private void KoniecGry(string wiadomosc, bool wygrana = false)
        {
            timerCzas.Stop();
            timerPojawianie.Stop();
            timerZnikanie.Stop();

            tableLayoutPanelPlansza.Enabled = false;

            
            if (wygrana)
            {
                int zuzytyCzas = GameSettings.CzasGry - pozostalyCzas;
                string wpis = $"Wygrałeś w czasie: {zuzytyCzas} s (Pozostało: {pozostalyCzas} s)";
                GameSettings.ListaWynikow.Add(wpis);
            }

            MessageBox.Show(wiadomosc, "Koniec Gry");
            this.Close();
        }
    }
}
