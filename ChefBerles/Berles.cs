using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ChefBerles
{
    internal class Berles
    {
        public int Uid { get; set; }
        public int Chefid { get; set; }
        public DateTime Startdate { get; set; }
        public DateTime Enddate { get; set; }
        public int Daily_rate { get; set; }
        public string Name { get; set; }
        public string Cuisine { get; set; }
        public int Total_price => Daily_rate * (Enddate - Startdate).Days;



        public Berles(int uid, int chefid, DateTime startdate, DateTime enddate, int daily_rate, string name, string cuisine)
        {
            Uid = uid;
            Chefid = chefid;
            Startdate = startdate;
            Enddate = enddate;
            Daily_rate = daily_rate;
            Name = name;
            Cuisine = cuisine;
        }

        public Berles()
        {
        }

        public Berles(string sor)
        {
            var adatok = sor.Split(',');
            Uid = int.Parse(adatok[0]);
            Chefid = int.Parse(adatok[1]);
            Startdate = DateTime.ParseExact(adatok[2], "yyyy-MM-dd", CultureInfo.InvariantCulture);
            Enddate = DateTime.ParseExact(adatok[3], "yyyy-MM-dd", CultureInfo.InvariantCulture);
            Daily_rate = int.Parse(adatok[4]);
            Name = adatok[5];
            Cuisine = adatok[6];

        }
    }
}


