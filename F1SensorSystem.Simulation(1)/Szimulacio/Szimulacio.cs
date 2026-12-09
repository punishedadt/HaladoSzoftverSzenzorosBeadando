using F1SensorSystem.Models;
using F1SensorSystem.Models.Enums;
using F1SensorSystem.Simulation.Sensors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using F1SensorSystem.Simulation.Esemenyek;

namespace F1SensorSystem.Simulation
{
    public class Szimulacio
    {
        private readonly List<Szenzor> szenzorok;
        private readonly List<Auto> autok;

        public event MeresiEsemenyKezelo UjMeresErkezett;
        public event KritikusEsemenyKezelo KritikusErtek;

        public Szimulacio()
        {
            szenzorok = new List<Szenzor>
            {
                new SebessegSzenzor("SEB_01", "S1"),
                new SebessegSzenzor("SEB_02", "S2"),
                new SzelSzenzor("SZEL_01", "S1"),
                new HomersekletSzenzor("HOM_01", "S1"),
                new EsoSzenzor("ESO_01", "S2"),
                new ParatartalomSzenzor("PAR_01", "S3")
            };

            autok = new List<Auto>
            {
                new Auto("CAR_44", "Lewis Hamilton", 44),
                new Auto("CAR_16", "Charles Leclerc", 16),
                new Auto("CAR_4", "Lando Norris", 4)
            };
        }

        public List<MeresiAdat> MeresiCiklus()
        {
            List<MeresiAdat> eredmenyek =
                new List<MeresiAdat>();

            foreach (Szenzor szenzor in szenzorok)
            {
                if (szenzor.Tipus == SzenzorTipus.Sebesseg)
                {
                    foreach (Auto auto in autok)
                    {
                        MeresiAdat adat =
                            szenzor.MerestVegez(auto.AutoId);

                        eredmenyek.Add(adat);

                        UjMeresErkezett?.Invoke(adat);

                        KritikusErtekEllenorzese(adat);
                    }
                }
                else
                {
                    MeresiAdat adat = szenzor.MerestVegez();

                    eredmenyek.Add(adat);

                    UjMeresErkezett?.Invoke(adat);

                    KritikusErtekEllenorzese(adat);
                }
            }

            return eredmenyek;
        }

        private void KritikusErtekEllenorzese(MeresiAdat adat)
        {
            string uzenet = null;

            switch (adat.SzenzorTipus)
            {
                case SzenzorTipus.Sebesseg:
                    if (adat.Ertek > 350)
                        uzenet = "350 km/h feletti sebesség, derating bekapcsolása!";
                    break;

                case SzenzorTipus.Szel:
                    if (adat.Ertek > 60)
                        uzenet = "Erős szél észlelve!";
                    break;

                case SzenzorTipus.Homerseklet:
                    if (adat.Ertek > 40)
                        uzenet = "Magas hőmérséklet!";
                    break;

                case SzenzorTipus.Eso:
                    if (adat.Ertek > 10)
                        uzenet = "Álló víz alakulhat ki a pályán!";
                    break;

                case SzenzorTipus.Paratartalom:
                    if (adat.Ertek > 90)
                        uzenet = "Magas páratartalom miatt eső közeledhet!";
                    break;
            }

            if (uzenet != null)
            {
                KritikusErtek?.Invoke(adat, uzenet);
            }
        }
    }
}
