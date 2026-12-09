using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using F1SensorSystem.Models.Enums;

namespace F1SensorSystem.Models
{
    public class MeresiAdat
    {
        public int Id { get; set; }

        public string SzenzorId { get; set; }

        public SzenzorTipus SzenzorTipus { get; set; }

        public string Palyaszakasz { get; set; }

        public double Ertek { get; set; }

        public string Mertekegyseg { get; set; }

        public DateTime Idopont { get; set; }

        public string AutoId { get; set; }

        public MeresiAdat(
            string szenzorId,
            SzenzorTipus szenzorTipus,
            string palyaszakasz,
            double ertek,
            string mertekegyseg,
            string autoId = null)
        {
            SzenzorId = szenzorId;
            SzenzorTipus = szenzorTipus;
            Palyaszakasz = palyaszakasz;
            Ertek = ertek;
            Mertekegyseg = mertekegyseg;
            Idopont = DateTime.Now;
            AutoId = autoId;
        }
        public MeresiAdat()
        {
        }
    }
}

