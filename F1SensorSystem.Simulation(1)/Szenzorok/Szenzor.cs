using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using F1SensorSystem.Models;
using F1SensorSystem.Models.Enums;

namespace F1SensorSystem.Simulation.Sensors
{
    public abstract class Szenzor
    {
        public string SzenzorId { get; set; }

        public string Palyaszakasz { get; set; }

        public SzenzorTipus Tipus { get; set; }

        public string Mertekegyseg { get; set; }

        public Szenzor(
            string szenzorId,
            string palyaszakasz,
            SzenzorTipus tipus,
            string mertekegyseg)
        {
            SzenzorId = szenzorId;
            Palyaszakasz = palyaszakasz;
            Tipus = tipus;
            Mertekegyseg = mertekegyseg;
        }

        protected abstract double MeresiErtekGeneralasa();

        public MeresiAdat MerestVegez(string autoId = null)
        {
            double ertek = MeresiErtekGeneralasa();

            return new MeresiAdat(
                SzenzorId,
                Tipus,
                Palyaszakasz,
                ertek,
                Mertekegyseg,
                autoId
            );
        }
        protected static readonly Random random = new Random();
    }
}
