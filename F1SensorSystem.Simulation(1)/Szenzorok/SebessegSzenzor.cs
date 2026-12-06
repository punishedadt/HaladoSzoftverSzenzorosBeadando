using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using F1SensorSystem.Models.Enums;

namespace F1SensorSystem.Simulation.Sensors
{
    public class SebessegSzenzor : Szenzor
    {
        private static Random random = new Random();

        public SebessegSzenzor(string szenzorId, string palyaszakasz)
            : base(szenzorId, palyaszakasz, SzenzorTipus.Sebesseg, "km/h")
        {
        }

        protected override double MeresiErtekGeneralasa()
        {
            return random.Next(60, 361);
        }
    }
}

