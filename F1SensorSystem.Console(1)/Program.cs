// See https://aka.ms/new-console-template for more information
using System;
using System.IO;
using System.Text;
using F1SensorSystem.Models;
using F1SensorSystem.Simulation;
using F1SensorSystem.ConsoleApp.Services;
using F1SensorSystem.ConsoleApp.Adatkezeles;

namespace F1SensorSystem.ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            using (AdatbazisKezelo adatbazis = new AdatbazisKezelo())
            {
                Szimulacio szimulacio = new Szimulacio();

                Adatgyujto adatgyujto =
                    new Adatgyujto(adatbazis);

                RiasztasKezelo riasztasKezelo =
                    new RiasztasKezelo(adatbazis);

                JsonExport jsonExport =
                    new JsonExport(adatbazis);

                Statisztika statisztika =
                    new Statisztika(adatbazis);

                // Események feliratkozása
                szimulacio.UjMeresErkezett +=
                    adatgyujto.AdatFogadas;

                szimulacio.UjMeresErkezett +=
                    MeresMegjelenitese;

                szimulacio.KritikusErtek +=
                    riasztasKezelo.RiasztasFogadas;

                szimulacio.KritikusErtek +=
                    RiasztasMegjelenitese;

                string valasztas;

                do
                {
                    Console.Clear();

                    Console.WriteLine("====== F1 SZENZORHALOZAT ======");

                    Console.WriteLine("1. Szimuláció indítása");
                    Console.WriteLine("2. Tárolt mérések");
                    Console.WriteLine("3. Riasztások");
                    Console.WriteLine("4. LINQ statisztikák");
                    Console.WriteLine("5. JSON-exportálás");
                    Console.WriteLine("0. Kilépés");

                    Console.Write("\nVálassz menüpontot: ");

                    valasztas = Console.ReadLine() ?? ""; //így nem lehet null az adat hanemcsak üres string

                    Console.WriteLine();

                    switch (valasztas)
                    {
                        case "1":
                            Console.Write("Mérési ciklusok száma: ");

                            int ciklusok;

                            if (int.TryParse(Console.ReadLine(),out ciklusok) && ciklusok > 0)
                            {
                                for (int i = 1; i <= ciklusok; i++)
                                {
                                    Console.WriteLine($"\n=== {i}. CIKLUS ===");

                                    szimulacio.MeresiCiklus();
                                }

                                Console.WriteLine("\nSzimuláció befejeződött.");
                            }
                            else
                            {
                                Console.WriteLine("Érvénytelen ciklusszám!");
                            }
                            break;

                        case "2":
                            Console.WriteLine("=== TÁROLT MÉRÉSEK ===");

                            foreach (MeresiAdat adat in
                                adatbazis.OsszesMeres())
                            {
                                MeresMegjelenitese(adat);
                            }

                            Console.WriteLine(
                                $"Összes mérés: " +
                                $"{adatbazis.MeresekSzama()}");
                            break;

                        case "3":
                            Console.WriteLine("=== RIASZTÁSOK ===");

                            foreach (Riasztas riasztas in
                                adatbazis.OsszesRiasztas())
                            {
                                RiasztasMegjelenitese(
                                    riasztas.Meres,
                                    riasztas.Uzenet);
                            }

                            Console.WriteLine($"Összes riasztás: " + $"{adatbazis.RiasztasokSzama()}");
                            break;

                        case "4":
                            statisztika.OsszesStatisztika();
                            break;

                        case "5":
                            jsonExport.TeljesExport();

                            Console.WriteLine("JSON-export sikeres!");

                            Console.WriteLine(
                                Path.GetFullPath(
                                    "F1SensorSystem.json"));
                            break;

                        case "0":
                            Console.WriteLine("Kilépés...");
                            break;

                        default:
                            Console.WriteLine("Érvénytelen menüpont!");
                            break;
                    }

                    if (valasztas != "0")
                    {
                        Console.WriteLine("\nNyomj meg egy gombot a folytatáshoz!");

                        Console.ReadKey();
                    }

                } while (valasztas != "0");
            }
        }

        static void MeresMegjelenitese(MeresiAdat adat)
        {
            Console.WriteLine(
                $"[MÉRÉS] {adat.Idopont:HH:mm:ss} | " +
                $"{adat.SzenzorId} | " +
                $"{adat.Palyaszakasz} | " +
                $"{adat.AutoId ?? "-"} | " +
                $"{adat.Ertek} {adat.Mertekegyseg}");
        }

        static void RiasztasMegjelenitese(
            MeresiAdat adat, string uzenet)
        {
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine(
                $"[RIASZTÁS] {adat.SzenzorId} | " +
                $"{adat.Ertek} {adat.Mertekegyseg} | " +
                $"{uzenet}");

            Console.ResetColor();
        }
    }
}

