using Klassen_Basics;
using Microsoft.VisualBasic;
using System.Numerics;
using System.Runtime.ConstrainedExecution;
using System.Xml.Linq;
using static Klassen_Basics.PunkteKonto;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Klassen
{
    internal class Program
    {


        static void Main(string[] args)
        {
            // Aufgabe Papier.
            Papier papiier1 = new Papier();
            papiier1.Info();
            //Aufgabe Fernseher
            TV fernseher = new TV();
            fernseher.TurnOn();
            fernseher.LowerVolum();
            fernseher.GetInfo();

            // Aufgabe Uhr 
            Uhr uhr01 = new Uhr();
            uhr01.SetzeZeit(22, 88);
            uhr01.Tick();
            uhr01.ZeigeZeit();

            Uhr uhr02 = new Uhr();
            uhr02.SetzeZeit(23, 59);
            uhr02.Tick();
            uhr02.ZeigeZeit();

            // Aufgabe Mensch
            Mensch Amil = new Mensch("Amil",true,186,88, 27);
            Amil.Vorstellen();
            Amil.Bewegung(new Vector2(3, 4));

           
            // Aufgabe PunkteKonto
            PunkteKonto[] konten = new PunkteKonto[4]; // Array mit Punktekonten erstellen und ausfüllen
            for (int i = 0; i < konten.Length; i++) 
            {
                konten[i] = new PunkteKonto();                            
            }
            Random rnd = new Random();
            while (true) // PunkteKonten mit zufälligen Verkehrssünden aussfüllen
            {
               
                int index = rnd.Next(0,konten.Length); // Zufälligen index, um Zugriff auf zufällige Konten zu bekommen
                int strafe = rnd.Next(1, 3); // wenn 1 dann LeichterVerstoß(). wenn 2 dann Schweres Delikt 

                if (strafe == 1) 
                {
                    konten[index].LiechterVerstoß();
                }
                else if (strafe == 2) 
                {
                    konten[index].SchweresDelikt();
                }

                int[] mussAbgeben = new int[konten.Length];  //Zum überprüfen ob alle den Führerschein abgeben müssen für jedes 1 heißt, er muss den Führerschein abgeben
                for (int i = 0; i < konten.Length; i++) 
                {
                    konten[i].StrafePrüfen(); // die bool mussFührerscheinAbgeben wird gechekt
                    if (konten[i].mussFührerscheinAbgeben == true) 
                    {
                        mussAbgeben[i] = 1;
                    }
                
                }
                if (mussAbgeben.Sum()== 4) // wenn alle konten den Führerschein abgeben müssen hat man vier Mal 1 => 1*4 = 4
                {
                    break;
                }

            }
            // Aufgabe Warenhaus
            // Testen der Methoden
            WarenHaus reference = new WarenHaus("IKEA", 35,560);
            reference.Info();
            reference.Kauf();
            reference.Verkauf();
            reference.Info();

            WarenHaus[] warenhäuse = new WarenHaus[3]; // array erstellen 
            for (int i = 0; i< warenhäuse.Length; i++)  // Array mit Objektenn ausfüllen
            {
                warenhäuse[i] = new WarenHaus("etwas", 20,300);
            }
            for (int i = 0; i<100; i++)
            {

                int temp = rnd.Next(0, 2); // if 1 Kauf, if 0 Verkauf
                int index = rnd.Next(0, warenhäuse.Length);
                if (temp == 0) 
                {
                    warenhäuse[index].Verkauf();                                                
                }
                else if (temp == 1) 
                {
                    warenhäuse[index].Kauf();                                
                }
            }
            foreach (WarenHaus x in warenhäuse) 
            {
                x.Info();
            
            }

        }
    }

    //    Aufgabe Papier:
    //Erstellen Sie die Klasse Papier:
    //• Es gibt eine Methode zur Berechnung der Fläche(Länge x Breite)
    //• Es gibt eine Methode zur Ausgabe der Fläche im Format:
    //"Das Papier mit der Länge xx.x cm und Breite yy.y cm hat eine Fläche von zz.z Quadratmeter.“
    //Erstellen Sie die Klasse Papier in C#. Erzeugen Sie dann in der
    //Main()-Methode der Klasse Program mehrere Objekte vom Typ
    //Papier mit unterschiedlichen Maßen und prüfen Sie die
    //Funktionalitäten.
    public class Papier
    {
        public float länge;
        public float breite;
        private float fläche;

        public float FlächeBerechnen()
        {
            fläche = länge * breite;
            Console.WriteLine($"Fläche: {fläche}");
            return fläche;
        }

        public void Info()
        {
            Console.WriteLine($"Das Papier mit der Länge {länge:F1} cm und Breite {breite:F1} cm hat eine Fläche von {fläche:F2} Quadrat meter");

        }
    }
    //  Aufgabe TV
    //Sie sollen die Klasse TV für ein einfaches Fernsehgerät erstellen.
    //Die Klasse soll folgende Attribute haben:
    //• switchedOn Speichert, ob das Gerät an oder aus ist
    //• volume Speichert die Lautstärke des Geräts
    //Folgende Operationen soll die Klasse zur Verfügung stellen:
    //• RaiseVolume() Steigert die Lautstärke.
    //• LowerVolume() Reduziert die Lautstärke.
    //• TurnOn() Schaltet das Gerät ein (Attribut switchedOn).
    //Gibt eine Meldung auf der Konsole aus.
    //• TurnOff() Schaltet das Gerät aus (Attribut switchedOn).
    //Gibt eine Meldung auf der Konsole aus.
    //• IsOn() Gibt den Zustand des Geräts zurück (Attribut switchedOn).
    //• GetInfo() Gibt Informationen über das Gerät auf der Konsole aus:
    //"Fernseher an/aus: Lautstärke=X"
    //a) Implementieren Sie die Klasse in C#. Erzeugen Sie anschließend im Hauptprogramm
    //mindestens ein TV-Objekt und testen Sie alle Funktionalitäten.
    //b) Erweitern Sie die Klasse, so dass die Lautstärke nur zwischen 0 und 100 liegen kann.
  
    enum Sender 
    {
     ARD =1,
     ZDF,
     WDR    
    }
    class TV
    {
        bool switchedOn;
        float volume = 50;
        Sender sender;

        public void RaiseVolume()
        {
            if (volume >= 0 && volume <= 100)
            {
                this.volume += 1;
            }


        }
        public void LowerVolum()
        {
            if (volume >= 0 && volume <= 100)
            {
                this.volume -= 1;
            }


        }
        public void TurnOn()
        {
            switchedOn = true;
            Console.WriteLine("Fernseher ist angeschaltet");
        }

        public void TurnOff()
        {
            switchedOn = false;
            Console.WriteLine("Der Fernseher ist ausgeschaltet");
        }

        public void GetInfo()
        {
            if (switchedOn)
            {
                Console.WriteLine($"Der Fernseher ist angeschaltet\nSender: {sender } Lautstärker: {volume}");
            }
            else Console.WriteLine($"Der Fernseher ist ausgeschaltet\nSender: {sender} Lautstärker: {volume}");
        }
       
    }

    // Aufgabe Uhr
    //Sie sollen die Klasse Uhr für eine einfache Digitaluhr erstellen.
    //Die Klasse soll folgende Attribute haben:
    //stunden – Speichert die aktuelle Stunde (0 bis 23)
    //minuten – Speichert die aktuelle Minute(0 bis 59)
    //Folgende Operationen soll die Klasse zur Verfügung stellen:
    //SetzeZeit(int stunden, int minuten) – Stellt die Uhrzeit ein.
    //ZeigeZeit() – Gibt die Uhrzeit auf der Konsole aus: "Es ist hh:mm Uhr." (mit führenden Nullen, also z.B. 08:05 und nicht 8:5)
    //Tick() – Lässt eine Minute vergehen.Achtung: Nach Minute 59 kommt Minute 0 und die Stunde erhöht sich.Nach 23:59 kommt 00:00.
    //a) Implementieren Sie die Klasse in C#. Erzeugen Sie anschließend in der Main()-Methode mehrere Uhr-Objekte mit unterschiedlichen Uhrzeiten und testen Sie alle Funktionalitäten, insbesondere den Übergang 23:59 → 00:00.
    //b) Erweitern Sie die Klasse, so dass SetzeZeit() nur gültige Werte übernimmt.Bei ungültigen Werten (z.B. 25:70) wird eine Meldung ausgegeben und die Uhrzeit bleibt unverändert.
    //c) Erweitern Sie die Klasse um eine Methode Vorstellen(int minuten), die die Uhr um eine beliebige Anzahl Minuten vorstellt(z.B. 60 Minuten bei der Umstellung auf Sommerzeit). Tipp: Können Sie dabei eine bereits vorhandene Methode wiederverwenden?
    //Bonus: Wecker
    //Erweitern Sie die Uhr zu einem Wecker:
    //Neue Attribute: weckStunden, weckMinuten und weckerAktiv(bool)
    //StelleWecker(int stunden, int minuten) – Setzt die Weckzeit und schaltet den Wecker ein.
    //WeckerAus() – Schaltet den Wecker aus.
    //Erreicht die Uhr durch Tick() die Weckzeit und ist der Wecker aktiv, wird "RIIIIING!" ausgegeben.
    //Schlummern() – Verschiebt die Weckzeit um 5 Minuten nach hinten.
    //Testen Sie den Wecker, indem Sie in der Main()-Methode die Uhr auf 06:55 stellen, den Wecker auf 07:00 stellen und die Uhr in einer Schleife 20 Minuten lang ticken lassen. Rufen Sie beim ersten Klingeln einmal Schlummern() auf. Wann klingelt es das zweite Mal?

    public struct Wecker
    {
        public int weckStunden;
        public int weckMinuten;
        public bool weckerAktiv;

    }
    class Uhr
    {
        private int stunde;
        private int min;
        Wecker wecker = new Wecker();

        public void SetzeZeit(int stunde, int min)
        {





            try
            {
                if (stunde < 0 || stunde >= 24 || min < 0 || min >= 60) // Fehler fangen
                {
                    throw new Exception("Error: Ungültige Eingaben. Die Zahlen müssen zwischen 0 und 60 sein");

                }
                this.stunde = stunde;
                this.min = min;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

            }
        }

        public void ZeigeZeit()
        {
            Console.WriteLine($"Es ist {stunde}:{min} Uhr");
        }
        public void Tick()
        {
            min += 1;
            if (min == 60)  // Min auf 0 zurücksetzen und Stunde um 1 erhöhen wenn min gleich 60 ist 
            {
                min = 0;
                stunde += 1;
                if (stunde == 24)
                {
                    stunde = 00;
                }
            }
        }
        public void Vorstellen(int min)
        {

            min += min;
            try
            {
                if (min > 60) { throw new Exception("Error: Minuten können nicht mehr als 60 betragen "); }
                if (min == 60)  // Min auf 0 zurücksetzen und Stunde um 1 erhöhen wenn min gleich 60 ist 
                {
                    min = 0;
                    stunde += 1;
                    if (stunde == 24)
                    {
                        stunde = 00;
                    }
                }
            }
            catch { }
        }

        public void StelleWecker(int stunden, int minuten)
        {
            wecker.weckStunden = stunden;
            wecker.weckMinuten = minuten;
            wecker.weckerAktiv = true;


        }
    }

    //  Aufgabe Fahrrad
    //Sie sollen die Klasse Fahrrad erstellen.
    //Die Klasse soll folgende Attribute haben:
    //farbe – Speichert die Farbe des Fahrrads
    //groesse – Speichert die Rahmengröße in Zoll
    //geschwindigkeit – Speichert die momentane Geschwindigkeit in km/h
    //Folgende Operationen soll die Klasse zur Verfügung stellen:
    //TrittSchneller() – Erhöht die Geschwindigkeit um 5 km/h.Gibt eine Meldung auf der Konsole aus.
    //Bremse() – Verringert die Geschwindigkeit um 5 km/h.Gibt eine Meldung auf der Konsole aus.
    //Anhalten() – Setzt die Geschwindigkeit auf 0.
    //GetInfo() – Gibt Informationen über das Fahrrad auf der Konsole aus: "Das rote Fahrrad (28 Zoll) fährt mit 15.0 km/h." bzw. "Das rote Fahrrad (28 Zoll) steht."
    //a) Implementieren Sie die Klasse in C#. Erzeugen Sie anschließend im Hauptprogramm mindestens zwei Fahrrad-Objekte mit unterschiedlicher Farbe und Größe und testen Sie alle Funktionalitäten.
    //b) Erweitern Sie die Klasse, so dass die Geschwindigkeit nie unter 0 km/h fallen kann und eine Höchstgeschwindigkeit nicht überschreitet.Die Höchstgeschwindigkeit soll ein eigenes Attribut sein, das beim Erzeugen des Objekts festgelegt wird (z.B.Kinderrad 15 km/h, Rennrad 60 km/h).
    //c) Erweitern Sie die Klasse, so dass das Fahrrad Gänge hat(1 bis 7) und mit HochSchalten() und RunterSchalten() geschaltet werden kann.In einem höheren Gang soll TrittSchneller() die Geschwindigkeit stärker erhöhen.Wie könnte ein solches Feature implementiert werden? Versuchen Sie eine Umsetzung...

    class Fahrrad
    {
        string farbe = "blau";
        float größe = 4;
        float geschwindigkeit = 5; // in km/h
        float maxSpeed;
        public void Trittschneller()
        {
            if (geschwindigkeit + 5 > maxSpeed) { geschwindigkeit = maxSpeed; return; }
            geschwindigkeit += 5;
            Console.WriteLine("Geschwindigkeit ist um 5 gestiegen.\nAktuelle Geschwindingkeit: " + geschwindigkeit + "km/h");
        }

        public void Bremsen()
        {
            if (geschwindigkeit - 5 < 0) { geschwindigkeit = 0; return; } // damit keine negative Geschwindigkeit entsteht
            geschwindigkeit -= 5;
            Console.WriteLine("Geschwindigkeit ist um 5 gesunken.\nAktuelle Geschwindingkeit: " + geschwindigkeit + "km/h");
        }
        public void Anhalten()
        {
            geschwindigkeit = 0;

        }
        public void GetInfo()
        {
            Console.WriteLine($"Das {farbe} Fahrrad ({größe}) fährt mit {geschwindigkeit} km/h");



        }
        public Fahrrad(float höchstGeschwindingkeit) // Konstruktor
        {
            this.maxSpeed = höchstGeschwindingkeit; // Grenze der Geschwindigkeit ( Max speed)
        }
    }

}
