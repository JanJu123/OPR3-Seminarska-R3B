using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NepremicnineLogika
{
    public class Stanovanje : Nepremicnina
    {
        private int _nadstropje;

        public int Nadstropje
        {
            get { return _nadstropje; }
            set { _nadstropje = value; }
        }

        public Stanovanje(string naslov, double cena, int nadstropje) : base(naslov, cena)
        {
            this.Nadstropje = nadstropje;
        }

        public override double IzracunajSkupnoCeno()
        {
            return Cena * (1 + STOPNJA_DAVKA);
        }

        public override string PridobiPodrobenOpis()
        {
            return $"STANOVANJE: {Naslov}, {Nadstropje}. nadstropje, Cena z davkom: {FormatirajCeno(IzracunajSkupnoCeno())}";
        }

        public override string ToString()
        {
            return $"STANOVANJE: {Naslov} ({Cena} €)";
        }
    }
}
