using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace F1SensorSystem.Models
{
    public class Auto
    {
        public string AutoId { get; set; }

        public string VersenyzoNev { get; set; }

        public int Rajtszam { get; set; }

        public Auto(string autoId, string versenyzoNev, int rajtszam)
        {
            AutoId = autoId;
            VersenyzoNev = versenyzoNev;
            Rajtszam = rajtszam;
        }
    }
}

