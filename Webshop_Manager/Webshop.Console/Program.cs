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
            string connString = "server=localhost;uid=root;database=WebshopManager;port=3306";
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
                                Console.WriteLine("Kategoriája: " + legnagy_legkis[1]);
                                Console.WriteLine("Ar: " + legnagy_legkis[2]);
                                Console.WriteLine("\nLEGOLCSOBB TERMEK\r\n-----------------------------------------");
                                Console.WriteLine("Termek neve: " + legnagy_legkis[3]);
                                Console.WriteLine("Kategoriája: " + legnagy_legkis[4]);
                                Console.WriteLine("Ar: " + legnagy_legkis[5]);
                                Console.WriteLine("\n-----------------------------------------\r\nAtlagos termekar: " + legnagy_legkis[6] + "\r\n-----------------------------------------");
                                break;
                            case 2:
                                List<string> Rendelesi_statisztika = database.Rendelesi_statisztika(connString);
                                Console.WriteLine("\n\n\n=========================================\r\n        RENDELESI STATISZTIKA\r\n=========================================\n");
                                Console.WriteLine("LEGNAGYOBB RENDELES\r\n-----------------------------------------");
                                Console.WriteLine("Rendelesazonosito: " + Rendelesi_statisztika[0]);
                                Console.WriteLine("Vasarlo: " + Rendelesi_statisztika[1]);
                                Console.WriteLine("Datum: " + Rendelesi_statisztika[2]);
                                Console.WriteLine("Vegosszeg: " + Rendelesi_statisztika[3]);
                                Console.WriteLine("\nLEGKISEBB RENDELES\r\n-----------------------------------------");
                                Console.WriteLine("Rendelesazonosito: " + Rendelesi_statisztika[4]);
                                Console.WriteLine("Vasarlo: " + Rendelesi_statisztika[5]);
                                Console.WriteLine("Datum: " + Rendelesi_statisztika[6]);
                                Console.WriteLine("Vegosszeg: " + Rendelesi_statisztika[7]);
                                Console.WriteLine("\n-----------------------------------------\r\nAtlagos rendelesi ertek: " + Rendelesi_statisztika[8] + "\r\n-----------------------------------------");
                                break;
                            case 3:
                                List<string[]> vasarlok = database.VasarloiOsszesites(connString);
                                Console.WriteLine("\n\n\n=============================================================\r\n                   VASARLOI OSSZESITES\r\n=============================================================\n");
                                Console.WriteLine($"{"Nev",-16}{"Telepules",-14}{"Rendelesek",-14}{"Osszesen"}");
                                Console.WriteLine("-------------------------------------------------------------");
                                foreach (string[] sor in vasarlok)
                                {
                                    Console.WriteLine($"{sor[0],-16}{sor[1],-14}{sor[2],9}{sor[3],14}");
                                }
                                Console.WriteLine("-------------------------------------------------------------");
                                break;
                            case 4:
                                Console.WriteLine("\n\n\n=========================================\r\n           TERMEKEK SZURESE\r\n=========================================\n");

                                Console.Write("Minimum ar (Ft): ");
                                int.TryParse(Console.ReadLine(), out int min);
                                Console.Write("Maximum ar (Ft): ");
                                int.TryParse(Console.ReadLine(), out int max);

                                Console.WriteLine("\nRendezes:");
                                Console.WriteLine("1 - Novekvo ar szerint");
                                Console.WriteLine("2 - Csokkeno ar szerint");
                                Console.Write("\nValasztas: ");
                                int.TryParse(Console.ReadLine(), out int rendezes);

                                List<string[]> talalatok = database.TermekSzures(connString, min, max, rendezes);

                                Console.WriteLine("\n=========================================\r\n               TALALATOK\r\n=========================================\n");
                                Console.WriteLine($"{"Kod",-6}{"Termek neve",-21}{"Kategoria",-15}{"Ar"}");
                                Console.WriteLine("------------------------------------------------");
                                foreach (string[] sor in talalatok)
                                {
                                    Console.WriteLine($"{sor[0],-6}{sor[1],-21}{sor[2],-15}{sor[3],6}");
                                }
                                Console.WriteLine("------------------------------------------------");
                                Console.WriteLine("\nTalalatok szama: " + talalatok.Count);
                                break;
                            case 5:
                                Console.WriteLine("\n\n\n=========================================\r\n          VASARLOI RENDELESEK\r\n=========================================\n");
                                Console.WriteLine("Add meg a vasarlo e-mail-cimet:");
                                string email = Console.ReadLine() ?? "";

                                string[]? vasarlo = database.VasarloAdatok(connString, email);
                                if (vasarlo == null)
                                {
                                    Console.WriteLine("\nNincs ilyen e-mail-cimu vasarlo!");
                                    break;
                                }

                                List<string[]> rendelesek = database.VasarloRendelesei(connString, email);

                                Console.WriteLine("\nVasarlo: " + vasarlo[0]);
                                Console.WriteLine("Telepules: " + vasarlo[1]);
                                Console.WriteLine("\n-------------------------------------------------------");
                                Console.WriteLine($"{"Rendeles",-10}{"Datum",-14}{"Termekek szama",-17}{"Vegosszeg"}");
                                Console.WriteLine("-------------------------------------------------------");
                                foreach (string[] sor in rendelesek)
                                {
                                    Console.WriteLine($"{sor[0],-10}{sor[1],-14}{sor[2],7}{sor[3],19}");
                                }
                                Console.WriteLine("-------------------------------------------------------");
                                Console.WriteLine("\nRendelesek szama: " + rendelesek.Count);
                                Console.WriteLine("Osszes vasarlas: " + vasarlo[2]);
                                Console.WriteLine("-------------------------------------------------------");
                                break;
                            case 6:
                                List<string> stat = database.WebshopStatisztika(connString);
                                Console.WriteLine("\n\n\n=========================================\r\n          WEBSHOP STATISZTIKA\r\n=========================================\n");
                                Console.WriteLine($"{"Osszes rendeles:",-26}{stat[0],8}");
                                Console.WriteLine($"{"Osszes rendelesi tetel:",-26}{stat[1],8}");
                                Console.WriteLine($"{"Osszes bevetel:",-26}{stat[2],8} Ft");
                                Console.WriteLine($"{"Atlagos rendelesi ertek:",-26}{stat[3],8} Ft");
                                Console.WriteLine("\n-----------------------------------------\r\nLEGNEPSZERUBB TERMEK\r\n-----------------------------------------");
                                Console.WriteLine(stat[4]);
                                Console.WriteLine("Eladott mennyiseg: " + stat[5] + " db");
                                Console.WriteLine("\n-----------------------------------------\r\nLEGAKTIVABB VASARLO\r\n-----------------------------------------");
                                Console.WriteLine(stat[6]);
                                Console.WriteLine("Rendelesek szama: " + stat[7]);
                                Console.WriteLine("\n=========================================");
                                break;
                        }   
                    }
                }
            }
        }
    }
}
