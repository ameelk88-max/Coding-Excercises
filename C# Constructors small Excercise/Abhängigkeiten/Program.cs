using System.Runtime.ConstrainedExecution;

namespace Abhängigkeiten
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Aufgabe Simpsons aufgabe testen
            Homer homer = new Homer();
            Merge merge = new Merge();
            Lisa lisa = new Lisa();

            lisa.Vorstellung();
            lisa.Fähigkeit();
            lisa.Ausgabe();

        }













        // Aufgabe E-Book:
        //Mit E-Book - Readern können Bücher in digitaler Form dargestellt werden.Es sollen Klassen
        //entwickelt werden, mit denen ein E-Book beschrieben werden kann.
        //Folgende Informationen über E-Books liegen vor:
        //„Ein E-Book verfügt über einen Autor sowie über ein Erscheinungsjahr und kann als geordnete
        //Ansammlung von digitalen Medien angesehen werden.Es steht eine Operation bereit, mit der
        //die Anzahl an Seiten als Integer-Wert berechnet werden kann.
        //Die Medien, aus denen sich ein E-Book zusammensetzt, werden häufig auch als Media-Assets
        //bezeichnet. Alle Media-Assets verfügen über einen Dateinamen, der den Speicherort im
        //Dateisystem angibt, die Dateigröße in Bytes und eine Angabe zur Sprache.
        //Spezielle Media-Assets für Texte, Bilder, Audios und Videos fassen Besonderheiten der
        //jeweiligen Kategorie zusammen:
        //• Text-Assets speichern zusätzlich die Anzahl an Zeichen;
        //• Bild- und Video-Assets die Pixeldimensionen;
        //• Audio- und Video-Assets die Spieldauer in Sekunden.
        //Alle Media-Assets enthalten eine Operation, die den Beitrag zur Seitenzahl berechnet.“
        //Für die Berechnung der Seitenzahlen soll Folgendes gelten:
        //• Bei Texten wird für 2.000 Zeichen jeweils eine Seite abgeschätzt.
        //• Bei Bildern und Videos wird die Pixelbreite unter Beibehaltung des Seitenverhältnisses auf 960
        //Pixel skaliert. Liegt die skalierte Pixelhöhe über 600 Pixel, wird eine Seite abgeschätzt,
        //andernfalls eine halbe Seite.
        //• Audiodaten tragen nicht zu einer Erhöhung der Seitenzahl bei.
        //Hinweis zur Skalierung:
        //Wenn die Breite des Bildes oder Videos fest auf x Pixel skaliert werden soll, so kann das mit der
        //Formel skalierteBreite = breite * (x / breite) dargestellt werden. Den Quotienten kann man dann
        //auch auf die Höhe anwenden: skalierteHoehe = hoehe * (x / breite).
        //a) Erstellen Sie ein UML-Klassendiagramm, das die beschriebenen Zusammenhänge abbildet.
        //Achten Sie auf die korrekten Beziehungen zwischen den Klassen.
        //b) Setzen Sie die im Klassendiagramm modellierten Klassen in C# um und testen Sie die
        //Implementierung

    }




    // Fehler zur Korrigieren Skalierung ändert die LokalenWerte und die Einheiten müssen in Float umgewandelt, (Auch bei float seiten = zeichenAnzahl / 2000; )
    // 4. SeitenAnzahl() gibt nichts zurück aber muss INT
    public class E_Book
    {
        private string autor;
        private string erscheinungsjahr;
        List<Media_Assets> Assets = new List<Media_Assets>();





        public E_Book(string autor, string erscheinungsjahr)
        {
            this.autor = autor;
            this.erscheinungsjahr = erscheinungsjahr;
        }

        public void SeitenAnzahl()
        {
            float summe = 0;
            foreach (Media_Assets asset in Assets)
            {
                summe += asset.BeitragAnSeiten();
            }
        }
        public void AddText(Media_Assets newAsset)
        {
            Assets.Add(newAsset);
        }

    }




    // Aufgabe Simpsons:
    //Die Familie Simpson besteht aus 5 Mitgliedern und soll entsprechend in (mindestens) 5 Klassen
    //abgebildet werden:
    //Homer Eigenschaften Vorname: Homer
    //Nachname: Simpson
    //Hautfarbe: Gelb
    //Wohnort: Evergreen Terrace 742, Springfield
    //Zähler: Anzahl gegessener Donuts
    //Fähigkeiten Vorstellung mit Vorname, Nachname, Wohnort und Hautfarbe
    //Donuts essen(Zähler erhöhen)
    //Ausgabe wie viele Donuts gegessen
    //Marge Eigenschaften Vorname: Marge
    //Nachname: Simpson
    //Hautfarbe: Gelb
    //Wohnort: Evergreen Terrace 742, Springfield
    //Zähler: Wie oft zum Frisör gegangen
    //Fähigkeiten Vorstellung mit Vorname, Nachname, Wohnort und Hautfarbe
    //Zum Frisör gehen(Zähler erhöhen)
    //Ausgabe wie oft zum Frisör gegangen
    //Bart Eigenschaften Vorname: Bart
    //Nachname: Simpson
    //Hautfarbe: Gelb
    //Wohnort: Evergreen Terrace 742, Springfield
    //Zähler: Wie oft Skateboard gefahren
    //Fähigkeiten Vorstellung mit Vorname, Nachname, Wohnort und Hautfarbe
    //Skateboard fahren(Zähler erhöhen)
    //Ausgabe wie oft Skateboard gefahren
    //Lisa Eigenschaften Vorname: Lisa
    //Nachname: Simpson
    //Hautfarbe: Gelb
    //Wohnort: Evergreen Terrace 742, Springfield
    //Zähler: Wie oft Saxophon gespielt
    //Fähigkeiten Vorstellung mit Vorname, Nachname, Wohnort und Hautfarbe
    //Saxophon spielen(Zähler erhöhen)
    //Ausgabe wie oft Saxophon gespielt
    //Maggie Eigenschaften Vorname: Maggie
    //Nachname: Simpson
    //Hautfarbe: Gelb
    //Wohnort: Evergreen Terrace 742, Springfield
    //Zähler: Wie oft am Schnuller genuckelt
    //Fähigkeiten Vorstellung mit Vorname, Nachname, Wohnort und Hautfarbe
    //Am Schnuller nuckeln(Zähler erhöhen)
    //Ausgabe wie oft am Schnuller genuckelt
    //Erstellen Sie die Klassen für die Simpsons und nutzen Sie dabei die Technik der Vererbung um
    //möglichst keine Eigenschaften und/oder Fähigkeiten mehrfach anzulegen.
    //a) Erstellen Sie zunächst ein UML - Klassendiagramm.
    //b) Setzen Sie das Klassendiagramm in C# um. Erstellen Sie danach in der Main()-Methode der
    //Klasse Program die fünf Familienmitglieder und testen Sie die Methoden



    // ich habe die Klasse Person erstellt, sie enthält die attribute und Fähigkeiten aller Familienmitglieder. Familienmitglieder haben jeweils
    // eine Klasse die von Person erbt
    abstract class Person
    {
        private string vorname;
        private string nachname;
        private string hautfarbe;
        private string wohnort = "Evergreen Terrace 742, Springfield";
        protected int zähler;

        public Person(string vorname, string nachname, string hautfarbe, int zähler)
        {
            this.vorname = vorname;
            this.nachname = nachname;
            this.hautfarbe = hautfarbe;
            this.zähler = zähler;

        }

        public void Vorstellung()
        {
            Console.WriteLine($"Ich bin {vorname} {nachname} meine Hautfarbe ist {hautfarbe}. Ich wohne in {wohnort}");
        }

        public void Fähigkeit()
        {
            zähler++;
        }

        public abstract void Ausgabe(); // Kein Rumpf, weil abstrakt ist

    }
    class Homer : Person
    {
        public Homer() : base("Homer", "Simpson", "Gelb", 0)
        {

        }

        public override void Ausgabe()
        {
            Console.WriteLine($"Ich habe {zähler} Donuts gegessen");
        }
    }

    class Merge : Person

    {

        public Merge() : base("Merge", "Simpson", "Gelb", 0)
        {

        }

        public override void Ausgabe()
        {
            Console.WriteLine($"Ich bin zum Frisör {zähler} mal gegangen");
        }
    }

    class Bart : Person 
    {

        public Bart() : base("Bart", "Simpson", "Gelb", 0)
        {
            
        }
        public override void Ausgabe()
        {
            Console.WriteLine($"Ich bin  {zähler} mal Skateboard gefahren");
        }

    }

    class Lisa: Person
    {

        public Lisa() : base("Lisa", "Simpson", "Gelb", 0)
        {

        }
        public override void Ausgabe()
        {
            Console.WriteLine($"Ich habe  {zähler} mal Saxophon gespielt");
        }

    }

    class Maggie : Person
    {

        public Maggie() : base("Maggie", "Simpson", "Gelb", 0)
        {

        }
        public override void Ausgabe()
        {
            Console.WriteLine($"Ich bin  {zähler} mal am Schnuller genuckelt");
        }

    }





    // Aufgabe Zoo-Besucher:
    //Zur Verwaltung der Eintrittskasse eines Zoos sollen entsprechende Besucherklassen entwickelt
    //werden.Die Zusammenhänge werden wie folgt beschrieben:
    //„Jeder Besucher hat einen Eintrittspreis.Unter den Besuchern können sich Kinder,
    //Erwachsene und Gruppen befinden.Kinder zahlen keinen Eintritt, Erwachsene zahlen 15 Euro
    //und Gruppen zahlen ab einer Gruppengröße von mindestens 5 Besuchern - 50 Euro Eintritt.
    //Jede Gruppe hat daher zusätzlich noch eine Angabe der Gruppengröße. Es soll für alle
    //Besucherarten möglich sein, die Personenanzahl sowie den Eintrittspreis zu ermitteln.“
    //Darüber hinaus soll eine Klasse Entrance entwickelt werden, die das Tagesgeschehen des
    //Zooeingangs repräsentiert. Die Klasse soll eine bestimmte Anzahl an Besuchern verwalten
    //können. Besucher sollen über eine AddVisitor()-Methode hinzugefügt werden können.
    //Außerdem sollen Methoden entwickelt werden, mit denen der Tagesumsatz (GetTurnover())
    //und die Anzahl an Besuchern(GetVisitors()) ermittelt werden können.
    //a) Entwickeln Sie ein UML-Klassendiagramm mit den Klassen Entrance, Visitor, Group,
    //Child und Adult.Zeichnen Sie die korrekten Beziehungen zwischen den Klassen ein.
    //b) Setzen Sie die Klassen in C# um. Erzeugen Sie in der Main()-Methode der Klasse Program
    //verschiedene Besucher - Typen und übergeben Sie diese an ein Objekt der Klasse Entrance.
    //Testen Sie anschließend die Funktionalitäten der Klasse Entrance.
}
