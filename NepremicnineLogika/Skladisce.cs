using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NepremicnineLogika
{
    public class Skladisce : Nepremicnina
    {
        private double _visinaStropa;

        public double VisinaStropa
        {
            get { return _visinaStropa; }
            set { _visinaStropa = value; }
        }

        public Skladisce(string naslov, double cena, double visina) : base(naslov, cena)
        {
            this.VisinaStropa = visina;
        }

        public override double IzracunajSkupnoCeno()
        {
            // Skladišče ima zaradi velikosti nižji davek ali specifičen strošek
            return Cena * (1 + (STOPNJA_DAVKA / 2));
        }

        public override string PridobiPodrobenOpis()
        {
            return $"SKLADIŠČE: {Naslov}, višina {VisinaStropa}m, Cena: {FormatirajCeno(IzracunajSkupnoCeno())}";
        }
    }
}
