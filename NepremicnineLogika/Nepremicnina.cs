using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NepremicnineLogika
{
    public interface IPrikazljiv
    {
        string PridobiPodrobenOpis();
    }

    public abstract class Nepremicnina : IPrikazljiv, IComparable<Nepremicnina>
    {
        public static int SteviloVsehNepremicnin = 0;
        public const double STOPNJA_DAVKA = 0.22;

        private readonly int _id;
        private readonly DateTime _datumVnosa;
        private string _naslov;
        private double _cena;

        public string Naslov
        {
            get { return _naslov; }
            set { _naslov = value; }
        }

        public double Cena
        {
            get { return _cena; }
            set
            {
                if (value < 0) _cena = 0;
                else _cena = value;
            }
        }

        public Nepremicnina(string naslov, double cena)
        {
            _id = ++SteviloVsehNepremicnin;
            _datumVnosa = DateTime.Now;
            this.Naslov = naslov;
            this.Cena = cena;
        }

        ~Nepremicnina()
        {
            Console.WriteLine($"Objekt z ID {_id} je bil uničen.");
        }

        public abstract double IzracunajSkupnoCeno();

        public virtual string PridobiPodrobenOpis()
        {
            return $"{Naslov} ({Cena} €)";
        }

        public static string FormatirajCeno(double znesek)
        {
            return znesek.ToString("N2") + " €";
        }

        public static double operator +(Nepremicnina a, Nepremicnina b)
        {
            return a.Cena + b.Cena;
        }

        public static bool operator >(Nepremicnina a, Nepremicnina b)
        {
            return a.Cena > b.Cena;
        }

        public static bool operator <(Nepremicnina a, Nepremicnina b)
        {
            return a.Cena < b.Cena;
        }

        public int CompareTo(Nepremicnina other)
        {
            if (other == null) return 1;
            int result = this.Cena.CompareTo(other.Cena);
            if (result == 0)
            {
                return string.Compare(this.Naslov, other.Naslov);
            }
            return result;
        }
    }
}

// Dodaj več tipov (skladišče, garaža...)
// Popravi DataGrid, da se podatki pravlno prikažejo
// Dodaj še kak konstruktor, override CompareTo, za primerjanje stanovanj, dinamičn izračunavanje vrednosti...