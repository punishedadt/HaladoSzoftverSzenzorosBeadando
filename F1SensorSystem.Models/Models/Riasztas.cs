using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1SensorSystem.Models
{
    public class Riasztas
    {
        public int Id { get; set; }

        public MeresiAdat Meres { get; set; }

        public string Uzenet { get; set; }

        public DateTime Idopont { get; set; }

        public Riasztas()
        {
        }

        public Riasztas(MeresiAdat meres, string uzenet)
        {
            Meres = meres;
            Uzenet = uzenet;
            Idopont = DateTime.Now;
        }
    }
}
