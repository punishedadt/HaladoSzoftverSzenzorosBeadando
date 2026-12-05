using System;
using System.Collections.Generic;
using System.Text;

namespace SzenzorHalozat.Models
{
    public abstract class Szenzor
    {
        public string Azonosito { get; set; }
        public string Palyaszakasz { get; set; }
        public bool Aktiv { get; set; }

        public abstract MeresiAdat Meres();
    }
}
