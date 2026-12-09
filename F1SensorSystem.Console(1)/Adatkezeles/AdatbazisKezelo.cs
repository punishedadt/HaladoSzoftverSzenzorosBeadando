using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LiteDB;
using F1SensorSystem.Models;

namespace F1SensorSystem.ConsoleApp.Adatkezeles
{
    public class AdatbazisKezelo : IDisposable
    {
        private readonly LiteDatabase adatbazis;

        private readonly ILiteCollection<MeresiAdat> meresek;

        private readonly ILiteCollection<Riasztas> riasztasok;

        public AdatbazisKezelo(
            string fajlnev = "F1SensorSystem.db")
        {
            adatbazis = new LiteDatabase(fajlnev);

            meresek = adatbazis.GetCollection<MeresiAdat>("meresek");

            riasztasok = adatbazis.GetCollection<Riasztas>("riasztasok");
        }

        public void MeresMentese(MeresiAdat adat)
        {
            meresek.Insert(adat);
        }

        public void RiasztasMentese(Riasztas riasztas)
        {
            riasztasok.Insert(riasztas);
        }

        public List<MeresiAdat> OsszesMeres()
        {
            return meresek.FindAll().ToList();
        }

        public List<Riasztas> OsszesRiasztas()
        {
            return riasztasok.FindAll().ToList();
        }

        public int MeresekSzama()
        {
            return meresek.Count();
        }

        public int RiasztasokSzama()
        {
            return riasztasok.Count();
        }

        public void AdatbazisTorlese()
        {
            riasztasok.DeleteAll();
            meresek.DeleteAll();
        }

        public void Dispose()
        {
            adatbazis.Dispose();
        }
    }
}
