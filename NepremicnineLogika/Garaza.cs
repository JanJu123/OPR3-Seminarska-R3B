using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NepremicnineLogika
{
    public class Garaza : Nepremicnina
    {
        public bool ImaElektriko { get; set; }

        public Garaza(string naslov, double cena, bool imaElektriko) : base(naslov, cena)
        {
            this.ImaElektriko = imaElektriko;
        }

        public override string ToString()
        {
            string elektrika = ImaElektriko ? "z elektriko" : "brez elektrike";
            return $"GARAŽA: {Naslov} ({Cena}€, {elektrika})";
        }
    }
}
