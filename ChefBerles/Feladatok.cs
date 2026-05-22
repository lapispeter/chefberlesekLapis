using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ChefBerles
{
    internal class Feladatok
    {
        private static List<Berles> lista = Storage.Beolvasas();

        //2. feladat: Kíválasztott hónapban mennyi volt a teljes bevétel?
        public static void Feladat2()
        {
            int ho = BekerSzam(1, 12);

            int osszeg = 0;

            foreach (Berles f in lista)
            {
                if (f.Startdate.Month == ho || f.Enddate.Month == ho)
                {
                    osszeg += f.Total_price;
                }
            }

            // Console.Clear();

            Console.WriteLine("A (z) " + ho + ". hó bevétele: " + osszeg + " euro");

        }
        // Segédfüggvény: szám bekérése min-max között
        // -----------------------
        static int BekerSzam(int min, int max)
        {
            int szam;

            while (true)
            {
                Console.Clear();
                Console.SetCursorPosition(0, 0);
                Console.Write($"Adj meg egy hónapot( {min} - {max} ) között: ");

                string input = Console.ReadLine();

                if (int.TryParse(input, out szam) && szam >= min && szam <= max)
                {
                    return szam;
                }
            }
        }

        //3. feladat: Mennyi volt a teljes éves bevétel?
        public static void Feladat3()
        {
            int osszeg = 0;

            foreach (Berles f in lista)
            {
                osszeg += f.Total_price;

            }
            Console.WriteLine("A teljes 2025-ös éves bevétel: " + osszeg + " euro");
        }

        //4. feladat: Melyik volt a legdrágább bérlés?
        public static void Feladat4()
        {
            var legdragabb = lista[0];

            foreach (Berles f in lista)
            {
                if (f.Total_price > legdragabb.Total_price)
                {
                    legdragabb = f;
                }
            }
            Console.WriteLine("A legdrágább bérlés: " + legdragabb.Name + " séftől volt, teljes ár: " + legdragabb.Total_price + " euro");

        }

        //5. feladat Számolja meg, hány különböző séfet béreltek ki az év során

        public static void Feladat5()
        {
            var berlesek = new HashSet<int>();
            foreach (Berles f in lista)
            {
                berlesek.Add(f.Chefid);
            }
            Console.WriteLine("Összesen " + berlesek.Count + " különböző séfet béreltek ki.");

        }

        // 6. feladat Határozza meg, melyik séfet bérelték ki a legtöbbször (a name mező alapján).
        public static void Feladat6()
        {
            var berlesek = new Dictionary<string, int>();
            foreach (Berles f in lista)
            {
                if (berlesek.ContainsKey(f.Name))
                {
                    berlesek[f.Name]++;
                }
                else
                {
                    berlesek[f.Name] = 1;
                }

            }

            var leggyakoribb = berlesek.OrderByDescending(x => x.Value).First();
            Console.WriteLine("A legtöbbször bérelt séf: " + leggyakoribb.Key + " (" + leggyakoribb.Value + " bérlés)");
        }

        // 7. feladat Csoportosítsa a bérléseket az cuisine mező szerint, majd írja ki, melyik séfhez hány bérlés tartozott.

        public static void Feladat7()
        {
            var chefek = new Dictionary<string, int>();
            foreach (Berles f in lista)
            {
                if (chefek.ContainsKey(f.Cuisine))
                {
                    chefek[f.Cuisine]++;
                }
                else
                {
                    chefek[f.Cuisine] = 1;
                }

            }

            Console.WriteLine("Bérlések száma konyhatípusonként:");
            foreach (var sef in chefek)
            {
                Console.WriteLine(sef.Key + ": " + sef.Value + " bérlés");
            }
        }

        //8. feladat Számítsa ki, átlagosan hány napig tartottak a bérlések 2025-ben.

        public static void Feladat8()
        {
            int osszNap = 0;
            foreach (Berles f in lista)
            {
                osszNap += (f.Enddate - f.Startdate).Days;
            }
            double atlag = (double)osszNap / lista.Count;
            Console.WriteLine("Átlagos bérlés időtartama: " + atlag.ToString("0.00") + " nap");
        }


    }
}
