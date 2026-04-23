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

            // Ustawienie równych wymiarów komórek
            for (int i = 0; i < GameSettings.PlanszaX; i++)
                tableLayoutPanelPlansza.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / GameSettings.PlanszaX));
            for (int i = 0; i < GameSettings.PlanszaY; i++)
                tableLayoutPanelPlansza.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / GameSettings.PlanszaY));

            // Generowanie przycisków
            for (int row = 0; row < GameSettings.PlanszaY; row++)
            {
                for (int col = 0; col < GameSettings.PlanszaX; col++)
                {
                    Button btn = new Button();
                    btn.Dock = DockStyle.Fill;
                    btn.Image = Properties.Resources.smietnik; // Ustawienie domyślnej grafiki śmietnika 
                    btn.Tag = "puste"; // Tag posłuży nam do sprawdzania co jest na przycisku
                    btn.Click += Przycisk_Click; // Podpięcie zdarzenia kliknięcia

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

        // Odliczanie czasu
        private void timerCzas_Tick(object sender, EventArgs e)
        {
            pozostalyCzas--;
            lblCzas.Text = $"Czas: {pozostalyCzas} s";

            if (pozostalyCzas <= 0)
            {
                KoniecGry("Czas minął! Nie złapałeś wszystkich.");
            }
        }

        // Mechanika pojawiania się zwierząt (co 3 sekundy)
        private void timerPojawianie_Tick(object sender, EventArgs e)
        {
            WyczyscPlansze(); // Upewnij się, że poprzednie zniknęły

            // Losuj pozycje dla Hyrax, Szopów i Krokodyla
            RozstawZwierze(GameSettings.LiczbaHyrax, Properties.Resources.hyraxa, "hyraxa");
            RozstawZwierze(GameSettings.LiczbaSzopow, Properties.Resources.szop, "szop");
            RozstawZwierze(GameSettings.LiczbaKrokodyli, Properties.Resources.krokodyl, "krokodyl");

            timerZnikanie.Start(); // Uruchom timer odpowiedzialny za zniknięcie (max 1 s)
        }

        // Mechanika znikania (po 1 sekundzie)
        private void timerZnikanie_Tick(object sender, EventArgs e)
        {
            timerZnikanie.Stop();
            WyczyscPlansze();
        }

        private void WyczyscPlansze()
        {
            foreach (var btn in wszystkiePrzyciski)
            {
                btn.Image = Properties.Resources.smietnik;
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

                // Jeśli pole jest puste, wstaw zwierzaka
                if (btn.Tag.ToString() == "puste")
                {
                    btn.Image = obrazek;
                    btn.Tag = tag;
                    wstawiono++;
                }
            }
        }

        // Mechanika klikania
        private void Przycisk_Click(object sender, EventArgs e)
        {
            Button klikniety = sender as Button;
            string typ = klikniety.Tag.ToString();

            if (typ == "hyraxa")
            {
                zdobytePunkty++; // Punkt za Hyraxe 
                klikniety.Tag = "puste";
                klikniety.Image = Properties.Resources.smietnik;

                // Gra kończy się sukcesem, gdy np. zdobędziemy wymagana ilosc punktów. Z instrukcji wynika, że wygrywamy "gdy złapiemy wszystkie" - zdefiniuj tu swój warunek wygranej np. zdobycie X punktów.
                if (zdobytePunkty >= 10) // Przykładowy warunek wygranej
                {
                    KoniecGry("Wygrana! Złapałeś wystarczająco Hyrax!");
                }
            }
            else if (typ == "szop")
            {
                zdobytePunkty--; // Strata punktu za Szopa 
            }
            else if (typ == "krokodyl")
            {
                KoniecGry("Przegrana! Zjadł Cię krokodyl."); // Gra kończy się porażką 
            }
        }

        private void KoniecGry(string wiadomosc)
        {
            timerCzas.Stop();
            timerPojawianie.Stop();
            timerZnikanie.Stop();

            tableLayoutPanelPlansza.Enabled = false; // Zablokowanie okna z planszą 

            MessageBox.Show(wiadomosc, "Koniec Gry"); // Popup informacyjny 
            this.Close(); // Zamknięcie okna gry i powrót do Menu
        }
    }
}
