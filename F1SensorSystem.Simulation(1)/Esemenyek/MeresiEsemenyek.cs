using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using F1SensorSystem.Models;

namespace F1SensorSystem.Simulation.Esemenyek
{
    public delegate void MeresiEsemenyKezelo(MeresiAdat meres);

    public delegate void KritikusEsemenyKezelo(
        MeresiAdat meres,
        string uzenet);
}
