using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;

namespace Enum_Struct
{
    internal class Struct_Aufgaben
    {

        /*Aufgabe 1:
    Verwenden Sie folgenden strukturierten Datentyp, um Datumswerte zu erfassen:

    enum Monat { Jan, Feb, Mar, Apr, Mai, Jun, Jul, Aug, Sep, Okt, Nov, Dez }
    enum Tag { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 ,13 ,14 ,15 ,16 ,17 ,18 ,19 ,20 ,21 ,22 ,23 ,24 ,25 ,26 ,27 ,28 ,29 ,30 ,31 }
    int Jahr ;
    Zugriff:
    struct Datum { 
    public int Tag; 
    public Monat Monat; 
    public int Jahr; 
    }
     das public kommt aus der Objekorientierung(Kapselung) und ist nötig, damit wir von Außen auf den Typen zugreifen könne
     ---------------------------------------------------------------------------
    date = new Datum(); 
    date.Monat = Monat.Jan; 
    date.Tag = 3;
    date.Monat = Monat.Jun; 
    date.Jahr = 2019;
    */
        public enum Monat { Jan, Feb, Mar, Apr, Mai, Jun, Jul, Aug, Sep, Okt, Nov, Dez }
        // enum Tag {Eins = 1,Zwei= 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 ,13 ,14 ,15 ,16 ,17 ,18 ,19 ,20 ,21 ,22 ,23 ,24 ,25 ,26 ,27 ,28 ,29 ,30 ,31 }
        int Jahr;
        public struct Datum
        {
            public int Tag;
            public Monat Monat;
            public int Jahr;
        }

        //Aufgabe 2:
        //Sie möchten gern Daten für eine Personalverwaltung erfassen und überlegen, welcher Datentyp dafür geeignet ist.
        //Folgende Information ist zu erfassen: Anrede, Vorname, Nachname, Geburtsdatum, Einstellungsdatum
        //Erzeugen Sie einen neuen strukturierten Datentyp, der diesen Anforderungen genügt.

       public struct Personalverwaltung // Struct mit den nötigen Werten erstellen
        {
            public string Anrede; // muss public sein damit man draf von außen zugreifen kann
            public string Vorname;
            public string Nachname;
            public Datum Geburtsdatum;
            public Datum Einstellungsdatum;
        }

        //Aufgabe 3:
        //Sie überlegen sich, daß es nicht nur einen Mitarbeiter in der Unternehmung geben wird(!). Welcher Datentyp wäre
        //geeignet mehrere Mitarbeiter eines Unternehmens zu erfassen? Codieren Sie o.g. in C#

        // Liste erstellen von Typ des struct (Personalverwaltung), dann die Werte beim Aufruf der Methode zuweisen
        List<Personalverwaltung> Mitarbeiter = new List<Personalverwaltung>(); // weil eine Liste flexibel ist.

        public void MitarbeiterPlatzieren(string Anrede, string Vorname, string Nachname, Datum GeburtsDatum, Datum Einstellungsdatum) 
        {
            // erstelle neuen object um seine Werte zuzuweisen, dann packe ihn in der Liste ein
            Personalverwaltung newMitarbeiter = new Personalverwaltung(); 
            newMitarbeiter.Anrede = Anrede;
            newMitarbeiter.Vorname = Vorname;
            newMitarbeiter.Nachname = Nachname;
            newMitarbeiter.Geburtsdatum = GeburtsDatum;
            newMitarbeiter.Einstellungsdatum = Einstellungsdatum;

            Mitarbeiter.Add(newMitarbeiter); 
        }
    }
}
