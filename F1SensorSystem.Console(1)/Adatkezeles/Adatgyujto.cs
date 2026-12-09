using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using F1SensorSystem.Models;
using F1SensorSystem.ConsoleApp.Adatkezeles;

namespace F1SensorSystem.ConsoleApp.Services
{
    public class Adatgyujto
    {
        private readonly List<MeresiAdat> meresek;

        private readonly AdatbazisKezelo adatbazis;

        public Adatgyujto(AdatbazisKezelo adatbazis)
        {
            this.adatbazis = adatbazis;

            meresek = new List<MeresiAdat>();
        }

        public void AdatFogadas(MeresiAdat adat)
        {
            adatbazis.MeresMentese(adat);

            meresek.Add(adat);
        }

        public List<MeresiAdat> OsszesMeres()
        {
            return new List<MeresiAdat>(meresek);
        }

        public int MeresekSzama()
        {
            return meresek.Count;
        }

        public void MeresekTorlese()
        {
            meresek.Clear();
        }
    }
}

