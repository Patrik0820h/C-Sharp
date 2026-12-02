using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Webshop_Manager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=========================================\r\n             WEBSHOP MANAGER\r\n=========================================\r\n");
            Console.WriteLine("1. CSV-adatok importálása\r\n2. Kimutatások\r\n0. Kilépés\r\n\nVálassz műveletet: ");
            var input = Console.ReadLine();
            int szam;

            if (!int.TryParse(input, out szam))
            {
                Console.WriteLine("Csak 0-1-2 szamokat adhatsz meg.");
            }

            if (szam == 1) 
            {

            }
        }
    }
}
