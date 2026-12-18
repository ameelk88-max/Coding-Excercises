using System.Numerics;
using System.Runtime.ConstrainedExecution;
using System.Xml.Linq;

namespace testen
{
    internal class Program
    {

        static void Main(string[] args)
        {

            Spieler ronaldo = new Spieler();
            ronaldo.Leben = 656;
            Console.WriteLine(ronaldo.Leben);
            ronaldo.Alter = 8;
            Console.WriteLine(ronaldo.Alter);



        }

        // Aufgabe 1:

        //Erstelle eine Klasse Spieler mit folgenden Anforderungen:
        //1. Ein privates Feld leben vom Typ int.
        //2. Eine öffentliche Property Leben.
        //3. get soll den Wert von leben zurückgeben.
        //4. set soll nur Werte zwischen 0 und 100 akzeptieren.

        class Spieler
        {
            int leben;
            public int Alter { get; set; } // (nur zum testen) schnellere Schreibweise hier wird der Wert direkt bei Eigenschaft gespeichert
            public int Leben
            {
                get
                {
                    return leben;
                }
                set
                {
                    // die Bedingung muss erfüllt werden sonst endet die Methode
                    if (value < 0 || value > 100) { Console.WriteLine("ungültige Zuweisung "); return; }
                    leben = value;
                }
            }

        } 
    }

        // Schwierige Übungsaufgabe: Bankkonto mit Properties(get und set)
        //Erstelle eine Klasse Bankkonto, die ein Bankkonto simuliert.

        //Anforderungen:
        //1. Das Konto besitzt ein privates Feld _kontostand.
        //2. Die Property Kontostand darf nur lesbar sein(get, kein set).
        //3. Die Property Kontoinhaber muss über get und set verfügen.Der Name darf nicht leer oder null sein.
        //4. Die Property Kreditlimit muss zwischen 0 und 5000 liegen.Ungültige Werte dürfen nicht übernommen werden.
        //5. Die Property Kontostand soll niemals negativ werden.
        //6. Erstelle eine Methode Einzahlen(decimal betrag), die nur positive Beträge akzeptiert.
        //7. Erstelle eine Methode Abheben(decimal betrag), die Geld nur abhebt, wenn der Kontostand nach der Abhebung nicht unter das Kreditlimit fällt.

       

    class Bankkonto
    {
        decimal _kontostand;
        string _kontoinhaber = "";
        decimal _kreditlimit;

        public Bankkonto(decimal kontostand, string kontoinhaber, decimal kreditlimit)
        {
            if (kontostand < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(kontostand), "Startkontostand darf nicht negativ sein.");
            }

            _kontostand = kontostand;
            KontoInhaber = kontoinhaber;   // über die Property, damit die Validierung greift
            Kreditlimit = kreditlimit;     // dito
        }

        public decimal Kontostand
        {
            get // nur lesbar
            {
                return _kontostand;
            }
        }

        public string KontoInhaber
        {
            get
            {
                return _kontoinhaber;
            }
            set // Inhaber darf nicht null oder leer sein
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Ungültiger Parameter");
                }
                _kontoinhaber = value;
            }
        }

        public decimal Kreditlimit
        {
            get
            {
                return _kreditlimit;
            }
            set
            {
                if (value < 0 || value > 5000)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Kreditlimit muss zwischen 0 und 5000 liegen.");
                }
                _kreditlimit = value;
            }
        }

        public void Einzahlen(decimal betrag)
        {
            if (betrag <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(betrag), "Nur positive Beträge sind erlaubt.");
            }
            _kontostand += betrag;
        }

        public void Abheben(decimal betrag)
        {
            if (betrag <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(betrag), "Der Betrag muss positiv sein.");
            }
            if (_kontostand - betrag < -_kreditlimit)
            {
                throw new InvalidOperationException("Abhebung nicht möglich: Kreditlimit würde überschritten.");
            }
            _kontostand -= betrag;
        }
    }
}


