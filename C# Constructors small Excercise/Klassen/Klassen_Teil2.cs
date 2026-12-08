using Klassen;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Reflection;
using System.Runtime.ConstrainedExecution;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Klassen_Basics
{
    // Aufgabe Mensch:
    //Erstellen Sie eine Klasse Mensch.Ein Mensch hat neben einem Namen und einem Geschlecht
    //auch Größe, Gewicht und Alter.Darüber hinaus hat ein Mensch eine gewisse Position (X, Y) an
    //der er sich befindet sowie einen gewissen Energievorrat.
    //Ein Mensch kann sich selbst vorstellen. Dabei nennt er alle Details seiner Eigenschaften, darunter
    //auch sein Alter.
    //Um seine Position zu verändern kann sich ein Mensch natürlich bewegen.Man kann ihm sagen,
    //wie weit er sich in X- und Y-Richtung bewegen soll.Diese Bewegung kostet ihn natürlich Energie,
    //nämlich die Summe des zurückgelegten Weges in X- und Y-Richtung.Ist nicht genügend Energie
    //vorhanden, kann der Mensch die gewünschte Bewegung auch nicht ausführen.
    //Um seinen Energievorrat aufzufüllen kann der Mensch essen. Allerdings ist sein Energievorrat
    //nach oben begrenzt (z.B.bei 100). Nimmt er beim Essen zu viel Energie zu sich, wird ihm schlecht
    //und die zu viel aufgenommene Energie wird ihm doppelt wieder abgezogen(Bsp.: 90 + 25 = 85).
    //a) Erstellen Sie die Klasse Mensch in C#. Erzeugen Sie in der Main()-Methode der Klasse
    //Program ein Objekt der Klasse Mensch und testen Sie alle Funktionalitäten.
    //b) Erzeugen Sie mit einer Schleife und einem kleinen Menu ein Spiel, in dem man den Mensch
    //steuern kann.
    internal class Mensch
    {
        string name = "";
        bool istMännlich;
        float größe;
        float gewicht;
        int alter;
        Vector2 position;
        float energievorrat = 100;
        int essenZähler = 0;

        public void Bewegung(Vector2 bewegung)
        {
            float zrurckgelegterAbstand = (float)Math.Sqrt((float)Math.Pow(bewegung.X, 2) + (float)Math.Pow(bewegung.Y, 2));// zurückgelegte Abstand mit Hilfe der Pythagoras Formel berechnen
            if (energievorrat - zrurckgelegterAbstand <= 0)
            {
                Console.WriteLine($"Nicht genug Energie! {name} kann sich nicht bewegen");
                return; // wenn der Mensch nicht genug Energie hat, darf er sich nicht bewegen(verlasse die Methode) }
            }

            position += bewegung; // neue Position berechnen
            energievorrat -= zrurckgelegterAbstand; // weil verbrauchte Energie vom Abstand abhängt
            Console.WriteLine("Aktulle Position" + position);
        }
        public void Essen()
        {
            energievorrat += 25;
            if (energievorrat > 100)
            {
                energievorrat = 100;  // Maximal 100 Energie
            }
            essenZähler++;
            if (essenZähler == 6) // wenn der Mensch viel ist verliert er Energie 
            {
                energievorrat -= 2 * 25;

            }
        }

        public Mensch(string name, bool istMännlich, float größe, float gewicht, int alter) // Konstruktor
        {
            this.name = name;
            this.istMännlich = istMännlich;
            this.größe = größe;
            this.gewicht = gewicht;
            this.alter = alter;
        }
        public void Vorstellen()
        {
            Console.WriteLine($"Hallo, ich bin {name}, bin {größe} cm groß, wiege {gewicht} und bin {alter} Jahre alt");
        }
    }

    //Aufgabe Punktekonto:
    //Der Punktekatalog für die Verkehrssünderkartei in Flensburg soll demnächst überarbeitet werden.
    //Damit die ganze Sache einfacher wird, soll es nur noch zwei Arten von Verkehrssünden geben:
    //• Leichter Verstoß(1 Punkt)
    //• Schweres Delikt(2 Punkte)
    //Entwickeln Sie eine Klasse Punktekonto, die diesen Sachverhalt abbilden kann.Die Sünden eines
    //Verkehrsteilnehmers sollen in einem Array vom Typ int mit maximal 10 möglichen Einträgen
    //gespeichert werden.Jede neue Eintragung soll immer an der ersten freien Stelle im Array erfolgen.
    //Wenn die letzte freie Stelle im Array belegt wurde, soll eine Meldung ausgegeben werden, dass
    //das Konto voll ist.
    //Die Klasse soll die folgenden öffentlichen Methoden anbietet:
    //• LeichterVerstoß(): 1 Punkt wird für das Punktekonto eingetragen und eine Meldung
    //auf der Konsole ausgegeben.
    //• SchweresDelikt(): 2 Punkte werden für das Punktekonto eingetragen und eine Meldung
    //auf der Konsole ausgegeben.
    //• Punktestand(): Die einzelnen eingetragenen Delikte werden aufgelistet,
    //gefolgt von der Summe der Punkte auf dem Konto.
    //Innerhalb der Klasse können Sie weitere private Felder/Methoden erstellen, wenn Sie dies für
    //sinnvoll halten.
    //a) Erstellen Sie die Klasse Punktekonto in C#. Erstellen Sie anschließend in der Main()-Methode
    //der Klasse Program mehrere Objekte der Klasse und testen Sie die Funktionalitäten.
    //Wenn das Konto voll ist, muss der betroffene Verkehrsteilnehmer seinen Führerschein abgeben.
    //Die Dauer richtet sich dabei nach der Summe der Punkte auf seinem Konto:
    //• bis 12 Punkte: 1 Monat
    //• 13 - 15 Punkte: 3 Monate
    //• 16 - 18 Punkte: 6 Monate
    //• über 18 Punkte: 1 Jahr
    //b) Erweitern Sie die Klasse, so dass bei einem vollen Punktekonto eine Meldung mit der
    //korrekten Dauer des Führerschein - Entzugs ausgegebenen wird.Markieren Sie außerdem das
    //Punktekonto als voll.
    //c) Erstellen Sie mehrere Punktekonten in einem Array und lassen sie in einer Schleife per Zufall
    //leichte oder schwere Verstöße auf die Konten eintragen.Beenden Sie die Schleife, wenn alle
    //ihren Führerschein abgeben mussten.
    public class PunkteKonto
    {
        int[] punkteKonto = new int[10];
        bool istVoll;
        public bool mussFührerscheinAbgeben;
        public void LiechterVerstoß()
        {
            for (int i = 0; i < punkteKonto.Length; i++) // Suche freie Stelle. ersteze sie durch 1 dann verlasse die Methode
            {


                if (punkteKonto[i] == 0)
                {
                    punkteKonto[i] = 1;
                    if (punkteKonto[punkteKonto.Length - 1] != 0)  // Prüft ob letzte Ziffer des Arrays belegt ist
                    {
                        istVoll = true;
                        Console.WriteLine("Das Konto ist Voll");
                    }
                    StrafePrüfen();
                    return;
                }

            }
        }
        public void SchweresDelikt()
        {
            for (int i = 0; i < punkteKonto.Length; i++) // Suche freie Stelle. ersteze sie durch 2 dann verlasse die Methode
            {
                if (punkteKonto[i] == 0)
                {
                    punkteKonto[i] = 2;
                    if (punkteKonto[punkteKonto.Length - 1] != 0)  // Prüft ob letzte Ziffer des Arrays belegt ist
                    {
                        istVoll = true;
                        Console.WriteLine("Das Konto ist Voll");
                    }
                    StrafePrüfen();
                    return;
                }
            }
        }
        public void PunktStand()
        {
            int tempZähler = 0; // Nummer der Verkehrssünde
            int anzahlPunkte = 0; // Speichert Summe der Punkte 
            foreach (int sünde in punkteKonto) // Suche in Array alle Werte die nicht 0 sind
            {
                if (sünde == 1)
                {
                    tempZähler++;
                    anzahlPunkte++;
                    Console.WriteLine($"{tempZähler}- Leichter Verstoß: 1");
                }
                else if (sünde == 2)
                {
                    tempZähler++;
                    anzahlPunkte = 2;
                    Console.WriteLine($"{tempZähler}- Schweres Delikt: 2");

                }

            }
            Console.WriteLine("Punkte insgesamt: " + anzahlPunkte);
        }
        public void StrafePrüfen() // Prüfe mithilfe von Switch, wie lange Führschein einbehalten wird.
        {
            int summPunkte = punkteKonto.Sum();

            switch (summPunkte)
            {
                case 12:
                    Console.WriteLine("Führschein für 1 Monat abnehmen");
                    mussFührerscheinAbgeben = true;
                    break;
                case >= 13 and <= 15:
                    Console.WriteLine("Führschein für 3 Monate abnehmen");
                    mussFührerscheinAbgeben = true;
                    break;
                case >= 16 and <= 18:
                    Console.WriteLine("Führschein für 6 Monate abnehmen");
                    mussFührerscheinAbgeben = true;
                    break;
                case > 18:
                    Console.WriteLine("Führschein für 1 Jahr abnehmen");
                    mussFührerscheinAbgeben = true;
                    break;
            }
        }

        //Aufgabe Warenhaus:
        //Erstellen Sie eine Klasse Warenhaus.Ein Warenhaus besitzt einen Namen, einen Warenbestand
        //und einen Kassenbestand.In der Klasse soll es eine Methode geben, die alle Informationen zum
        //Warenhaus auf der Konsole ausgibt.Darüber hinaus soll es jeweils eine Methode zum Einkauf und
        //eine Methode zum Verkauf geben.Beim Einkauf wird der Kassenbestand um 10 verringert und der
        //Warenbestand um 1 erhöht, sofern genügend Geld in der Kasse ist.Beim Verkauf wird der
        //Kassenbestand um 20 erhöht und der Warenbestand um 1 verringert, sofern der Warenbestand
        //nicht bereits 0 ist.
        //a) Erstellen Sie die Klasse „Warenhaus“ und planen diese zuallererst in einem UML-
        //Klassendiagramm(siehe Folien).
        //b) Erstellen Sie die Klasse Warenhaus in C#. Erzeugen Sie dann in der Main()-Methode der
        //Klasse Program ein Warenhaus - Objekt und testen Sie die Methoden.
        //c) Erweitern Sie die Methoden zum Einkauf und Verkauf so, dass man den Methoden jeweils eine
        //Anzahl an Waren übergeben kann.Achten Sie auf die Gültigkeitsprüfungen!
        //Wegen des großen Erfolgs haben Sie sich entschlossen eine ganze Kette von Warenhäusern zu
        //eröffnen, die Sie natürlich in einem Array speichern.
        //d) Schreiben Sie eine Schleife, die 100 mal zufällig ein Warenhaus auswählt und eine zufällige
        //Aktion(Einkauf oder Verkauf) durchführt.Geben Sie anschließend die Daten zu jedem
        //einzelnen Warenhaus aus und errechnen sie für alle Warenhäuser zusammen den
        //Gesamtumsatz.

        public class WarenHaus
        {
            string name ="Standard";
            int warenBestand = 50;
            int kassenBestand = 250;

            public WarenHaus(string name, int warenBestand, int kassenBestand)
            {
                this.name = name;
                this.warenBestand = warenBestand;
                this.kassenBestand = kassenBestand;
            }

            public void Info()
            {
                Console.WriteLine("Name: " + name + "\nWarenbestand: " + warenBestand + "\nKassenbestand: " + kassenBestand);

            }
            public void Kauf() // ändere die Variabeln leciht
            {
                if (kassenBestand - 10 <= 0)
                {
                    kassenBestand -= 10;
                    warenBestand += 1;
                }
            }
            public void Kauf(int numb) //Overlord um Anzahl der Ware zu bestimmen
            {
                if (kassenBestand - 10 <= 0)
                {
                    kassenBestand -= 10*numb;
                    warenBestand += 1*numb;
                }
            }
            public void Verkauf()// ändere die Variabeln leciht
            {
                if (warenBestand != 0)
                {
                    kassenBestand += 20;
                    warenBestand -= 1;
                }
            }
            public void Verkauf(int anzahl) //Overlord um Anzahl der Ware zu bestimmen
            {
                if (warenBestand != 0)
                {
                    kassenBestand += 20*anzahl;
                    warenBestand -= 1*anzahl;
                }
            }

        }
    }
}
