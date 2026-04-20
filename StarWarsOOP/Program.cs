using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace StarWarsOOP
{
    internal class Program
    {
        static List<Karakter> karakterek = new List<Karakter>(); //objektumlista

        static void Main(string[] args)
        {
            AdatBeolvas();
            //AdatKiir();
            JedikListaja();
            legerosebbSith();
            pirosLezerkard();

            Console.ReadLine();
        }

        private static void pirosLezerkard()
        {
            foreach (var item in karakterek)
            {
                if (item.Lezerkard == "Piros" && item.Rend == "Jedi")
                {
                    Console.WriteLine("\n" + item.karakterKiir());
                }
            }
        }

        private static void legerosebbSith()
        {
            int maxMidiklorian = 0;
            string maxMidNev = "";
            foreach (var item in karakterek)
            {
                if (item.Midiklorian>maxMidiklorian && item.Rend == "Sith")
                {
                    maxMidiklorian = item.Midiklorian;
                    maxMidNev = item.Nev;
                }
            }
            Console.WriteLine($"\nA legerősebb Sith: {maxMidNev} midiklorián szám: {maxMidiklorian}");
        }

        private static void JedikListaja()
        {
            foreach (var item in karakterek)
            {
                if (item.Rend == "Jedi")
                {
                    Console.WriteLine(item.karakterKiir());
                }
            }
        }

        private static void AdatKiir()
        {
            foreach (var item in karakterek)
            {
                Console.WriteLine(item.karakterKiir());
            }
        }

        private static void AdatBeolvas()
        {
            try
            {
                using (StreamReader olvas = new StreamReader("star-wars.csv"))
                {
                    olvas.ReadLine();
                    while (!olvas.EndOfStream)
                    {
                        string[] sor = olvas.ReadLine().Split(',');
                        var egyKarakter = new Karakter(sor[0], sor[1], sor[2], int.Parse(sor[3]));
                        karakterek.Add(egyKarakter);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
