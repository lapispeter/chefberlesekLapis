using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ChefBerles
{
    internal class Storage
    {
        public static List<Berles> Beolvasas()
        {
            var berlesek = new List<Berles>();

            var sorok = File.ReadAllLines("chef_berlesek_2025.csv").Skip(1);

            foreach (var sor in sorok)
            {
                berlesek.Add(new Berles(sor));

            }

            return berlesek;
        }
    }
}
