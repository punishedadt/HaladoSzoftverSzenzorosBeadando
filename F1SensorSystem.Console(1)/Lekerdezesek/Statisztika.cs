using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using F1SensorSystem.Models.Enums;

namespace F1SensorSystem.ConsoleApp.Adatkezeles
{
    public class Statisztika
    {
        private readonly AdatbazisKezelo adatbazis;

        public Statisztika(AdatbazisKezelo adatbazis)
        {
            this.adatbazis = adatbazis;
        }

        // 1. Autók átlagsebessége
        public void AtlagSebessegAutonkent()
        {
            var eredmeny = adatbazis.OsszesMeres()
                .Where(m => m.SzenzorTipus ==
                    SzenzorTipus.Sebesseg)
                .GroupBy(m => m.AutoId)
                .Select(g => new
                {
                    AutoId = g.Key,
                    Atlag = g.Average(m => m.Ertek)
                });

            Console.WriteLine("=== AUTOK ATLAGSEBESSEGE ===");

            foreach (var adat in eredmeny)
            {
                Console.WriteLine(
                    $"{adat.AutoId}: {adat.Atlag:F2} km/h");
            }
        }

        // 2. Legnagyobb szélsebesség
        public void MaxSzelSebesseg()
        {
            var szelek = adatbazis.OsszesMeres()
                .Where(m => m.SzenzorTipus ==
                    SzenzorTipus.Szel)
                .ToList();

            Console.WriteLine("=== MAXIMALIS SZELSEBESSEG ===");

            if (szelek.Count == 0)
            {
                Console.WriteLine("Nincs szelmeres.");
                return;
            }

            double maximum = szelek.Max(m => m.Ertek);

            Console.WriteLine($"{maximum} km/h");
        }

        // 3. Kritikus csapadékmérések
        public void KritikusEsoMeresek()
        {
            var eredmeny = adatbazis.OsszesMeres()
                .Where(m => m.SzenzorTipus ==
                    SzenzorTipus.Eso && m.Ertek > 10)
                .OrderByDescending(m => m.Ertek);

            Console.WriteLine("=== KRITIKUS ESOMERESEK ===");

            foreach (var adat in eredmeny)
            {
                Console.WriteLine(
                    $"{adat.Palyaszakasz} | " +
                    $"{adat.Ertek} mm/h | " +
                    $"{adat.Idopont}");
            }
        }

        // 4. Átlaghőmérséklet szektoronként
        public void AtlagHomersekletSzektoronkent()
        {
            var eredmeny = adatbazis.OsszesMeres()
                .Where(m => m.SzenzorTipus ==
                    SzenzorTipus.Homerseklet)
                .GroupBy(m => m.Palyaszakasz)
                .Select(g => new
                {
                    Szektor = g.Key,
                    Atlag = g.Average(m => m.Ertek)
                });

            Console.WriteLine("=== ATLAGHOMERSEKLET ===");

            foreach (var adat in eredmeny)
            {
                Console.WriteLine(
                    $"{adat.Szektor}: {adat.Atlag:F2} °C");
            }
        }

        // 5. Mérések száma szenzortípusonként
        public void MeresekTipusonkent()
        {
            var eredmeny = adatbazis.OsszesMeres()
                .GroupBy(m => m.SzenzorTipus)
                .Select(g => new
                {
                    Tipus = g.Key,
                    Darab = g.Count()
                });

            Console.WriteLine("=== MERESEK TIPUSONKENT ===");

            foreach (var adat in eredmeny)
            {
                Console.WriteLine(
                    $"{adat.Tipus}: {adat.Darab} db");
            }
        }

        // 6. Leggyorsabb autó
        public void LeggyorsabbAuto()
        {
            var eredmeny = adatbazis.OsszesMeres()
                .Where(m => m.SzenzorTipus ==
                    SzenzorTipus.Sebesseg)
                .OrderByDescending(m => m.Ertek)
                .FirstOrDefault();

            Console.WriteLine("=== LEGGYORSABB AUTO ===");

            if (eredmeny == null)
            {
                Console.WriteLine("Nincs sebessegmeres.");
                return;
            }

            Console.WriteLine(
                $"{eredmeny.AutoId}: " +
                $"{eredmeny.Ertek} km/h | " +
                $"{eredmeny.Palyaszakasz}");
        }

        public void OsszesStatisztika()
        {
            AtlagSebessegAutonkent();
            Console.WriteLine();

            MaxSzelSebesseg();
            Console.WriteLine();

            KritikusEsoMeresek();
            Console.WriteLine();

            AtlagHomersekletSzektoronkent();
            Console.WriteLine();

            MeresekTipusonkent();
            Console.WriteLine();

            LeggyorsabbAuto();
            Console.WriteLine();
        }
    }
}

