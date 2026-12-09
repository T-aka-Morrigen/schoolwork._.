using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace idojaras
{
    internal class MeresKezelo
    {
        //statisztikai methodz
        public static void OsszesMeresiAdatKi(List<Meres> meresiadatok)
        {
            foreach (Meres item in meresiadatok)
            {
                Console.WriteLine("Dátum:\t\t|Város:\t\t|Hőmérséklet:\t\t|Csapadék:");
                Console.WriteLine(new string('-',20));
                Console.WriteLine(item.ToString());
            }
        }


        public static int FagyosNapok(List<Meres> meresiadatok)
        {
            int napokSzama = 0;
            foreach (Meres MeresiAdat in meresiadatok)
            {
                if (MeresiAdat.Homerseklet < 0)
                    napokSzama++;
            }
            return napokSzama;
        }

        public static void Keres(List<Meres> meresiadatok)
        {
            Console.Write("Add meg a keresendő város nevét:");
            string varosNev = Console.ReadLine();
            int sorszam = 1;
            foreach (Meres MeresiAdat in meresiadatok)
            {
                if (MeresiAdat.Varos == varosNev)
                    Console.WriteLine($"{sorszam++}. {MeresiAdat.ToString()}"); 
            }
            return ;
        }
    }
}
