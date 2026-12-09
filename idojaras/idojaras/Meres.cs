using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace idojaras
{
    internal class Meres
    {
        //adatok tarolasa
        public string Datum {  get; set; }
        public string Varos { get; set; }
        public double Homerseklet { get; set; }
        public double Csapadek { get; set; }

        public Meres(string line)
        {
            string[] adatok = line.Split(';');
            Datum= adatok[0];
            Varos= adatok[1];
            Homerseklet = double.Parse(adatok[2]);
            Csapadek = double.Parse(adatok[3]);
        }

        public override string ToString()
        {
            if(Varos.Length<7) return $"{Datum}\t|{Varos}\t\t|hőmérséklet: {Homerseklet} °C\t|{Csapadek} mm";
            else return $"{Datum}\t|{Varos}\t|hőmérséklet: {Homerseklet} °C\t|{Csapadek} mm";
        }
    }
}
