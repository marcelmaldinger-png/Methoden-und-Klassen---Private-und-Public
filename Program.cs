using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Methoden
{
    internal class Program
    {
       

        static void Main(string[] args)
        {
            DruckeTrennlinie();
            begruessung();

            Greet("Max");
            DruckeTrennlinie();
            Console.WriteLine(GroessteZahl(10, 25));

            int[] MeineZahlen = { 1, 5, 32, 7, 3 };
            Console.WriteLine(BerechneDurchschnitt(MeineZahlen));
            Console.WriteLine(Addiere(3,1));
            Console.WriteLine(Addiere(3, 1,6));
            Begruesse("Max",5);
            Begruesse("Peter");

            Taschenrechner Rechner = new Taschenrechner();
            {
                
                Console.WriteLine(Rechner.Addiere(4, 2));
                Console.WriteLine(Rechner.Subtrahiere(52, 45));
                Console.WriteLine(Rechner.Multipliziere(4, 7));

            }

            Sparschwein Geld = new Sparschwein();
            Geld.Kontostand = 1000;
            Geld.Einzahlung(700);
            Geld.Anzeigen();
          

        }

        static void begruessung()
        {
            string begruessung = "Hallo, willkommen zu meinem Programm!";

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine(begruessung);
            }

        }
        static void DruckeTrennlinie()
        {
        Console.WriteLine("--------------------");

        }

        static void Greet(string name)
        {

            Console.WriteLine($"Hallo {name}");
        }

        static int GroessteZahl(int zahl1, int zahl2)
        {
            if (zahl1 > zahl2)
            {
                return zahl1;
            }
            else
            {
                return zahl2;
            }
            
        }

        static double BerechneDurchschnitt(int[] zahlen)
        {
            double summe = 0;
            
            foreach (var zahl in zahlen)
            {
                summe += zahl;
               


            }
            return summe / zahlen.Length;
        }

        static int Addiere(int a, int b)
        {
            return a + b;
        }

        static int Addiere(int a, int b, int c)
        {
            return a + b + c;
        }

        static void Begruesse(string name)
        {
            Console.WriteLine($"Hallo {name}");
        }
        static void Begruesse(string name, int anzahl)
        {
            

            for (int i = 0; i < anzahl; i++)
            {
                Console.WriteLine(name);
            }
        }
    }
}

