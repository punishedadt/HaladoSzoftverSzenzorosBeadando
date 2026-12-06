using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using F1SensorSystem.Models.Enums;

namespace F1SensorSystem.Simulation.Sensors
{
    public class SzelSzenzor : Szenzor
    {
        private static Random random = new Random();

        public SzelSzenzor(string szenzorId, string palyaszakasz)
            : base(szenzorId, palyaszakasz, SzenzorTipus.Szel, "km/h")
        {
        }

        protected override double MeresiErtekGeneralasa()
        {
            return random.Next(0, 101);
        }
    }
}
