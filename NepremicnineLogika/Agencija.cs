using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NepremicnineLogika
{
    /// <summary>
    /// Delegat, ki določa podpis za dogodke v razredu Agencija.
    /// </summary>
    /// <param name="sporocilo">Besedilo obvestila, ki se pošlje ob sprožitvi dogodka.</param>
    public delegate void AgencijaDogodekHandler(string sporocilo);

    /// <summary>
    /// Razred Agencija upravlja z zbirko nepremičnin in omogoča obveščanje preko dogodkov.
    /// </summary>
    public class Agencija
    {
        private List<Nepremicnina> _seznam = new List<Nepremicnina>();

        /// <summary>
        /// Dogodek, ki se sproži ob vsaki spremembi (dodajanju) v zbirki nepremičnin.
        /// </summary>
        public event AgencijaDogodekHandler ObSpremembiZbirke;

        /// <summary>
        /// Doda novo nepremičnino v seznam in sproži dogodek za GUI.
        /// </summary>
        /// <param name="n">Objekt nepremičnine, ki ga dodajamo.</param>
        public void Dodaj(Nepremicnina n)
        {
            _seznam.Add(n);

            if (ObSpremembiZbirke != null)
            {
                ObSpremembiZbirke($"SISTEM: Dodana nepremičnina na naslovu {n.Naslov}.");
            }
        }

        /// <summary>
        /// Vrne skupno število nepremičnin v agenciji.
        /// </summary>
        public int Stevilo
        {
            get
            {
                return _seznam.Count;
            }
        }

        /// <summary>
        /// Razvrsti nepremičnine v seznamu po ceni (uporablja IComparable).
        /// </summary>
        public void Sortiraj()
        {
            _seznam.Sort();
        }

        /// <summary>
        /// Indekser za dostop do nepremičnin preko zaporedne številke.
        /// </summary>
        /// <param name="indeks">Indeks nepremičnine v seznamu.</param>
        /// <returns>Objekt Nepremicnina na podanem mestu.</returns>
        public Nepremicnina this[int indeks]
        {
            get { return _seznam[indeks]; }
            set { _seznam[indeks] = value; }
        }
    }
}


// Dodaj README.md, navodila za uporabnike
// Datoteka ki vsebuje razlago vsake funkcije v poljubnem classu
// Dodaj še datoteko o testnih primerih in rezultatih, ter ugotovitvah