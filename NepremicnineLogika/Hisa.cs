using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NepremicnineLogika
{
    public class Hisa : Nepremicnina
    {
        private double _velikostZemljisca;

        public double VelikostZemljisca
        {
            get { return _velikostZemljisca; }
            set { _velikostZemljisca = value; }
        }

        public Hisa(string naslov, double cena, double zemljisce) : base(naslov, cena)
        {
            this.VelikostZemljisca = zemljisce;
        }

        public override double IzracunajSkupnoCeno()
        {
            return (Cena * (1 + STOPNJA_DAVKA)) + 500;
        }

        public override string PridobiPodrobenOpis()
        {
            return $"HIŠA: {Naslov}, Zemljišče: {VelikostZemljisca} m2, Cena z davkom in stroški: {FormatirajCeno(IzracunajSkupnoCeno())}";
        }

        public override string ToString()
        {
            return $"HIŠA: {Naslov} ({Cena} €)";
        }
    }
}
