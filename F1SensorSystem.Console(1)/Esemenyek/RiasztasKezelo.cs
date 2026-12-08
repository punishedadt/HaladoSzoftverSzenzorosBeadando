using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using F1SensorSystem.Models;

namespace F1SensorSystem.ConsoleApp.Services
{
    public class RiasztasKezelo
    {
        private readonly List<Riasztas> riasztasok;

        public RiasztasKezelo()
        {
            riasztasok = new List<Riasztas>();
        }

        public void RiasztasFogadas(
            MeresiAdat meres, string uzenet)
        {
            Riasztas riasztas = new Riasztas(meres, uzenet);

            riasztasok.Add(riasztas);
        }

        public List<Riasztas> OsszesRiasztas()
        {
            return new List<Riasztas>(riasztasok);
        }

        public int RiasztasokSzama()
        {
            return riasztasok.Count;
        }

        public void RiasztasokTorlese()
        {
            riasztasok.Clear();
        }
    }
}

