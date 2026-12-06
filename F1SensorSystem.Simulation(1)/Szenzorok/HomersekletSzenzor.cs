using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using F1SensorSystem.Models.Enums;

namespace F1SensorSystem.Simulation.Sensors
{
    public class HomersekletSzenzor : Szenzor
    {
        private static Random random = new Random();

        public HomersekletSzenzor(string szenzorId, string palyaszakasz)
            : base(szenzorId, palyaszakasz, SzenzorTipus.Homerseklet, "°C")
        {
        }

        protected override double MeresiErtekGeneralasa()
        {
            return random.Next(-5, 46);
        }
    }
}
