using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Methoden
{
    internal class Taschenrechner
    {
        
    public int Addiere(int a, int b)
        {
            return a + b;
        }

        public int Subtrahiere(int a, int b)
        {
            return a - b;
        }

        public int Multipliziere (int a, int b)
        {
            return a * b;
        }


    }
    class Sparschwein
    {
        private int kontostand = 0;

        public int Kontostand
        {
            get { return kontostand; }
            set
            {
                if (value >= 0) kontostand = value;
            }
        }

        public void Einzahlung(int Zahlung)
        {
            
            
            kontostand += Zahlung;
            Console.WriteLine($"Sie haben erfolgreich {Zahlung} Euro eingezahlt");
           

        }

        public void Anzeigen()
        {
            Console.WriteLine($"Neuer Kontostand beträgt {kontostand}");
            if (kontostand <= 0)
                Console.WriteLine($"Du bist ne arme Sau {kontostand}");
        } 
    }


}
