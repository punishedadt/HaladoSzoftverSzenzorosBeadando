using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Newtonsoft.Json;

namespace F1SensorSystem.ConsoleApp.Adatkezeles
{
    public class JsonExport
    {
        private readonly AdatbazisKezelo adatbazis;

        public JsonExport(AdatbazisKezelo adatbazis)
        {
            this.adatbazis = adatbazis;
        }

        public void MeresekExportalasa(
            string fajlnev = "meresek.json")
        {
            var meresek = adatbazis.OsszesMeres();

            string json = JsonConvert.SerializeObject(
                meresek, Formatting.Indented);

            File.WriteAllText(fajlnev, json);
        }

        public void RiasztasokExportalasa(
            string fajlnev = "riasztasok.json")
        {
            var riasztasok = adatbazis.OsszesRiasztas();

            string json = JsonConvert.SerializeObject(
                riasztasok, Formatting.Indented);

            File.WriteAllText(fajlnev, json);
        }

        public void TeljesExport(
            string fajlnev = "F1SensorSystem.json")
        {
            var adatok = new
            {
                Meresek = adatbazis.OsszesMeres(),
                Riasztasok = adatbazis.OsszesRiasztas()
            };

            string json = JsonConvert.SerializeObject(
                adatok, Formatting.Indented);

            File.WriteAllText(fajlnev, json);
        }
    }
}

