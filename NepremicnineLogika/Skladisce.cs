using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NepremicnineLogika
{
    public class Skladisce : Nepremicnina
    {
        public double VisinaStropa { get; set; }

        public Skladisce(string naslov, double cena, double visina) : base(naslov, cena)
        {
            this.VisinaStropa = visina;
        }

        public override string ToString()
        {
            return $"SKLADIŠČE: {Naslov} ({Cena}€, Višina: {VisinaStropa}m)";
        }
    }
}
