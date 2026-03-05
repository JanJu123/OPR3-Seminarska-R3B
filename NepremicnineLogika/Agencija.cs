using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NepremicnineLogika
{
     
    public delegate void AgencijaDogodekHandler(string sporocilo);

    public class Agencija
    {
        private List<Nepremicnina> _seznam = new List<Nepremicnina>();

        public event AgencijaDogodekHandler ObSpremembiZbirke;

        public void Dodaj(Nepremicnina n)
        {
            _seznam.Add(n);


            if (ObSpremembiZbirke != null)
            {

                ObSpremembiZbirke($"SISTEM: Dodana nepremičnina na naslovu {n.Naslov}.");
            }
        }

        public int Stevilo 
        { 
            get { 
                return _seznam.Count;
            } 
        }

        public void Sortiraj()
        {
            _seznam.Sort();
        }

        public Nepremicnina this[int indeks]
        {
            get { return _seznam[indeks]; }
            set { _seznam[indeks] = value; }
        }
    }
}
