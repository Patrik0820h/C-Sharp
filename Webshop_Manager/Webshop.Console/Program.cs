using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebShop.Logic;

namespace Webshop_Manager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string connString = "server=localhost;uid=root;database=WebshopManager;port=3307";
            var database = new DatabaseService();

            while (true)
            {
                Console.WriteLine("\n\n\n=========================================\r\n             WEBSHOP MANAGER\r\n=========================================\r\n");
                Console.Write("1. CSV-adatok importálása\r\n2. Kimutatások\r\n0. Kilépés\r\n\nVálassz műveletet: ");
                var input = Console.ReadLine();
                int szam;

                if (!int.TryParse(input, out szam))
                {
                    Console.WriteLine("Csak 0-1-2 szamokat adhatsz meg.");
                    continue;
                }

                if (szam == 0)
                {
                    return;
                }

                if (szam == 1)
                {
                    database.DropService(connString);
                    database.ImportService(connString);

                    List<int> eredmenyek = database.ImportEredmenyek(connString);

                    Console.WriteLine("\n\n\n=========================================\r\n             IMPORT EREDMENY\r\n=========================================\n");
                    Console.WriteLine("Termekek szama: " + eredmenyek[1]);
                    Console.WriteLine("Kategoriak szama: " + eredmenyek[0]);
                    Console.WriteLine("Vasarlok szama: " + eredmenyek[2]);
                    Console.WriteLine("Rendelesek szama: " + eredmenyek[3]);
                    Console.WriteLine("Rendelesi tetelek szama: " + eredmenyek[4] + "\n");
                    Console.WriteLine("-----------------------------------------\r\nAdatbazisba mentes: SIKERES\r\n-----------------------------------------\n");
                    Console.WriteLine("A feldolgozas befejezodott!\r\n");
                    Console.WriteLine("Nyomj ENTER-t a folytatashoz...");
                    Console.ReadLine();
                }

                if (szam == 2)
                {
                    while (true)
                    {
                        Console.WriteLine("\n\n\n=========================================\r\n             KIMUTATASOK\r\n=========================================\n");
                        Console.WriteLine("1. Legdragabb es legolcsobb termek");
                        Console.WriteLine("2. Legnagyobb es legkisebb rendeles");
                        Console.WriteLine("3. Vasarlok osszesitett vasarlasa");
                        Console.WriteLine("4. Termekek rendezese es szurese");
                        Console.WriteLine("5. Rendelesek keresese vasarlo alapjan");
                        Console.WriteLine("6. Rendelesi statisztika");
                        Console.WriteLine("0. Vissza\n");
                        Console.Write("Valassz muveletet:");

                        if (!int.TryParse(Console.ReadLine(), out int valasztas))
                        {
                            continue;
                        }

                        if (valasztas == 0)
                        {
                            break;
                        }

                        switch (valasztas)
                        {
                            case 1:
                                List<string> legnagy_legkis = database.ArStatisztika(connString);
                                Console.WriteLine("\n\n\n=========================================\r\n        TERMEKEK ARSTATISZTIKAJA\r\n=========================================\n");
                                Console.WriteLine("LEGDRAGABB TERMEK\r\n-----------------------------------------");
                                Console.WriteLine("Termek neve: " + legnagy_legkis[0]);
                                break;
                            case 2:
                                // Legnagyobb es legkisebb rendeles
                                break;
                                // ... 3-6
                        }
                    }
                }
            }
        }
    }
}
