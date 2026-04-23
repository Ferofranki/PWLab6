using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PWLab6
{
    public static class GameSettings
    {
        public static int PlanszaX { get; set; } = 3;
        public static int PlanszaY { get; set; } = 4;
        public static int LiczbaHyrax { get; set; } = 4;
        public static int LiczbaSzopow { get; set; } = 4;
        public static int LiczbaKrokodyli { get; set; } = 1;
        public static int CzasGry { get; set; } = 37;

        public static List<string> ListaWynikow { get; set; } = new List<string>();
    }
}
