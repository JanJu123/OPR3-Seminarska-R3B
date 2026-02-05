using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NepremicnineLogika
{
    public class Agencija
    {
        private List<Nepremicnina> _seznam = new List<Nepremicnina>();

        public void Dodaj(Nepremicnina n) => _seznam.Add(n);

        public int Stevilo => _seznam.Count;

        public void Sortiraj() => _seznam.Sort();

        public Nepremicnina this[int indeks]
        {
            get { return _seznam[indeks]; }
            set { _seznam[indeks] = value; }
        }
    }
}
