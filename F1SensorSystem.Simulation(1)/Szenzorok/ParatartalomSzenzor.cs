using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using F1SensorSystem.Models.Enums;

namespace F1SensorSystem.Simulation.Sensors
{
    public class ParatartalomSzenzor : Szenzor
    {
        private static Random random = new Random();

        public ParatartalomSzenzor(string szenzorId, string palyaszakasz)
            : base(szenzorId, palyaszakasz, SzenzorTipus.Paratartalom, "%")
        {
        }

        protected override double MeresiErtekGeneralasa()
        {
            return random.Next(20, 101);
        }
    }
}
