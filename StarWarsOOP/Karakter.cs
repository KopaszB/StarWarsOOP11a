using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StarWarsOOP
{
    internal class Karakter
    {
        public Karakter(string nev, string rend, string lezerkard, int midiklorian)
        {
            Nev = nev;
            Rend = rend;
            Lezerkard = lezerkard;
            Midiklorian = midiklorian;
        }

        public string Nev { get; set; }
        public string Rend { get; set; }
        public string Lezerkard { get; set; }
        public int Midiklorian { get; set; }

        public string karakterKiir()
        {
            return $"{Nev,-25}{Rend,-6}{Lezerkard,-10}{Midiklorian}";
        }
    }
}
