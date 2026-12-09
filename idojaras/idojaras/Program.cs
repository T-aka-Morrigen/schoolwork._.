using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace idojaras
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            int menupont;
            string filename = "idojaras.csv";
            string homedir = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string filepath = Path.Combine(homedir, filename);

            if (!File.Exists(filepath))
            {
                Console.WriteLine($"A megadott faűájl nem létezik {filepath}. Csicskaa");
                Console.WriteLine($"A program nem müködik te gyász {filename}");
                Console.WriteLine("Kilépés, a program vége...");
                return;
            }
            List<Meres> meresiadatok = new List<Meres>();
            string[] idojarasAdatok = File.ReadAllLines(filepath);

            foreach (string line in idojarasAdatok.Skip(1))
            {
                meresiadatok.Add(new Meres(line));
            }

            //Menü kialakítása
            do
            {
                Console.Clear();
                Console.WriteLine(" === IDŐJÁRÁSI MÉRÉSEK ELEMZÉSE ===");
                Console.WriteLine("1 - Összes mérés kiírása");
                Console.WriteLine("2 - Fagyos mérések megszámlálása(< 0 °C)");
                Console.WriteLine("3 - Keresés városnév alapján");
                Console.WriteLine("0 - Kilépés");
                Console.Write("Válassz egy menüpontot: ");
               menupont = int.Parse(Console.ReadLine());

                Thread.Sleep(500);


                switch(menupont)
                {
                    case 0:
                        break;
                    case 1:
                        Console.Clear();
                        //mereskezelo-bol fgv
                        MeresKezelo.OsszesMeresiAdatKi(meresiadatok);
                        Console.ReadLine();
                        break;
                    case 2:
                        Console.Clear();
                        //fagyos meres
                        Console.WriteLine(MeresKezelo.FagyosNapok(meresiadatok));
                        Console.ReadLine();
                        break;
                    case 3:
                        //keress varosnev alapjan
                        Console.Clear();
                        MeresKezelo.Keres(meresiadatok);
                        Console.ReadLine();
                        break;
                }
            }
            while (menupont!=0);
            Console.WriteLine("Kilépés, a program vége...");
        }
    }
}
