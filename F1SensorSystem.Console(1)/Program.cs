// See https://aka.ms/new-console-template for more information


using System;
using F1SensorSystem.Models;
using F1SensorSystem.Simulation;
using F1SensorSystem.ConsoleApp.Services;

namespace F1SensorSystem.ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Szimulacio szimulacio = new Szimulacio();
            Adatgyujto adatgyujto = new Adatgyujto();
            RiasztasKezelo riasztasKezelo = new RiasztasKezelo();

            // Mérési események
            szimulacio.UjMeresErkezett += adatgyujto.AdatFogadas;
            szimulacio.UjMeresErkezett += MeresMegjelenitese;

            // Riasztási események
            szimulacio.KritikusErtek += riasztasKezelo.RiasztasFogadas;
            szimulacio.KritikusErtek += RiasztasMegjelenitese;

            Console.WriteLine("=== F1 SZENZORHALOZAT ===");
            Console.WriteLine();

            // Mérési ciklusok
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"=== {i}. MERESI CIKLUS ===");

                szimulacio.MeresiCiklus();

                Console.WriteLine();
            }

            // Összesítés
            Console.WriteLine("=== OSSZESITES ===");

            Console.WriteLine(
                $"Meresek szama: {adatgyujto.MeresekSzama()}");

            Console.WriteLine(
                $"Riasztasok szama: {riasztasKezelo.RiasztasokSzama()}");

            Console.WriteLine();

            // Riasztási előzmények
            Console.WriteLine("=== RIASZTASI ELOZMENYEK ===");

            foreach (Riasztas riasztas in riasztasKezelo.OsszesRiasztas())
            {
                Console.WriteLine(
                    $"{riasztas.Idopont:HH:mm:ss} | " +
                    $"{riasztas.Meres.SzenzorId} | " +
                    $"{riasztas.Meres.Palyaszakasz} | " +
                    $"{riasztas.Meres.Ertek} " +
                    $"{riasztas.Meres.Mertekegyseg} | " +
                    $"{riasztas.Uzenet}");
            }

            Console.ReadKey();
        }

        static void MeresMegjelenitese(MeresiAdat adat)
        {
            Console.WriteLine(
                $"[MERES] {adat.SzenzorId} | " +
                $"{adat.Palyaszakasz} | " +
                $"{adat.Ertek} {adat.Mertekegyseg}");
        }

        static void RiasztasMegjelenitese(
            MeresiAdat adat, string uzenet)
        {
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine(
                $"[RIASZTAS] {adat.SzenzorId} | " +
                $"{adat.Ertek} {adat.Mertekegyseg} | " +
                $"{uzenet}");

            Console.ResetColor();
        }
    }
}
