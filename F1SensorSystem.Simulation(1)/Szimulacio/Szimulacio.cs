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
        private List<Szenzor> szenzorok;


        public event MeresiEsemenyKezelo UjMeresErkezett;

        public event KritikusEsemenyKezelo KritikusErtek;
        public Szimulacio()
        {
            szenzorok = new List<Szenzor>();

            szenzorok.Add(new SebessegSzenzor("SEB_01", "S1"));
            szenzorok.Add(new SebessegSzenzor("SEB_02", "S2"));
            szenzorok.Add(new SzelSzenzor("SZEL_01", "S1"));
            szenzorok.Add(new HomersekletSzenzor("HOM_01", "S1"));
            szenzorok.Add(new EsoSzenzor("ESO_01", "S2"));
            szenzorok.Add(new ParatartalomSzenzor("PAR_01", "S3"));
        }

        public List<MeresiAdat> MeresiCiklus()
        {
            List<MeresiAdat> eredmenyek = new List<MeresiAdat>();

            foreach (Szenzor szenzor in szenzorok)
            {
                MeresiAdat adat;

                if (szenzor.Tipus == SzenzorTipus.Sebesseg)
                {
                    adat = szenzor.MerestVegez("CAR_44");
                }
                else
                {
                    adat = szenzor.MerestVegez();
                }

                eredmenyek.Add(adat);
                UjMeresErkezett?.Invoke(adat);

                KritikusErtekEllenorzese(adat);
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
                        uzenet = "Kiemelkedoen magas sebesseg!";
                    break;

                case SzenzorTipus.Szel:
                    if (adat.Ertek > 60)
                        uzenet = "Eros szel eszlelve!";
                    break;

                case SzenzorTipus.Homerseklet:
                    if (adat.Ertek > 40)
                        uzenet = "Magas homerseklet!";
                    break;

                case SzenzorTipus.Eso:
                    if (adat.Ertek > 10)
                        uzenet = "Eros eso eszlelve!";
                    break;

                case SzenzorTipus.Paratartalom:
                    if (adat.Ertek > 90)
                        uzenet = "Magas paratartalom!";
                    break;
            }

            if (uzenet != null)
            {
                KritikusErtek?.Invoke(adat, uzenet);
            }
        }

    }
}
