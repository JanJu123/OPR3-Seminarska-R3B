using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NepremicnineLogika
{
    public class Garaza : Nepremicnina
    {
        private bool _imaElektriko;

        public bool ImaElektriko
        {
            get { return _imaElektriko; }
            set { _imaElektriko = value; }
        }

        public Garaza(string naslov, double cena, bool elektrika) : base(naslov, cena)
        {
            this.ImaElektriko = elektrika;
        }

        public override double IzracunajSkupnoCeno()
        {
            // Garaža ima samo osnovni davek
            return Cena * (1 + STOPNJA_DAVKA);
        }

        public override string PridobiPodrobenOpis()
        {
            string status = ImaElektriko ? "z elektriko" : "brez elektrike";
            return $"GARAŽA: {Naslov}, {status}, Cena: {FormatirajCeno(IzracunajSkupnoCeno())}";
        }
    }
}
