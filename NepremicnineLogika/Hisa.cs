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
            get 
            { 
                return _velikostZemljisca; 
            }
            set 
            { 
                _velikostZemljisca = value; 
            }
        }


        public Hisa(string naslov, double cena, double zemljisce): base(naslov, cena)
        {
            this.VelikostZemljisca = zemljisce;
        }

    
        public override double IzracunajSkupnoCeno()
        {
            double osnovnaCena = base.IzracunajSkupnoCeno();
            return osnovnaCena + 500;
        }

        public override string ToString()
        {
            return $"HIŠA: {Naslov} ({Cena}€, Zemljišče: {VelikostZemljisca}m2)";
        }
    }
}
