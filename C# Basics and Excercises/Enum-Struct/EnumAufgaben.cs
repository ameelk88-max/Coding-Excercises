using System.Net.NetworkInformation;
using System.Threading.Channels;

namespace Enum_Struct
{
    internal class EnumAufgaben
    {
       

        static void Main(string[] args)
        {
            //1. Wochentage-Enum
             Wochentag currentDay = new Wochentag();
             currentDay = Wochentag.Donnerstag; // das kann man eigentlich direkt machen
            Console.WriteLine(currentDay);
            //  2. Farben-Enum
            FarbeAnzeigen(currentColor);

            //3. Schwierigkeitsgrade in einem Spiel
            Schwierigkeitsgrad gameDifficlty = Schwierigkeitsgrad.mittel;
            Console.WriteLine(gameDifficlty);

            // 4. Status eines Dokumentes
            StateSpeichern(DokumentsStatus.InBearbeitung);
            Console.WriteLine(currentDokumentState);

            //5. Richtungen in einem Spiel
            Console.WriteLine(mainCharakter);

            Struct_Aufgaben obj = new Struct_Aufgaben(); // Referenz um die Methode der Klasse Struct_Aufgaben ausführen können


        }

        //1. Wochentage-Enum
        //Erstelle eine Enum, die die Wochentage von Montag bis Sonntag darstellt.Gib anschließend ein Beispiel,
        //wie man diese Enum verwendet, um z. B.den aktuellen Tag auszugeben.
        enum Wochentag 
        {
         Montag, //0 Note: die Variabeln sind vom Typ int
         Dienstag, //1
         Mittwoch, // 2
         Donnerstag,
         Freitag,
         Samstag
        }

      //  2. Farben-Enum
     //Erstelle eine Enum, die die Grundfarben Rot, Blau, Grün sowie deren Mischformen wie Gelb, Magenta und Cyan
     //enthält.Nutze diese Enum in einer Methode, die die Farbe auf der Konsole ausgibt.
     enum Farben 
     {
       blau,
       Rot,
       Grün,
       Gelb,
       Magneta,
       Cyan
     }
        static Farben currentColor = Farben.Cyan;
        static void FarbeAnzeigen(Farben farbe)
        {
            currentColor = farbe;
            Console.WriteLine(currentColor);
        }

        //3. Schwierigkeitsgrade in einem Spiel
        //Erstelle eine Enum, die verschiedenen Schwierigkeitsgrade eines Spiels abbildet: Leicht, Mittel, Schwer,
        //Experte.Verwende diese Enum, um beispielsweise die ausgewählte Schwierigkeit anzuzeigen.

        enum Schwierigkeitsgrad 
        {
        leicht,
        mittel,
        schwierig
        }

      // 4. Status eines Dokumentes
      //Definiere eine Enum, die den Status eines Dokumentes beschreibt: Erstellt, In Bearbeitung,
      //Überprüft, Veröffentlicht, Archiviert. Zeige, wie man den aktuellen Status eines Dokumentes speichern und abfragen kann.

        enum DokumentsStatus 
        {
         Erstellt,
         InBearbeitung,
         Überprüft,
         Veröffentlicht,
         Archiviert
        }

        static DokumentsStatus currentDokumentState = new DokumentsStatus();
        // die Methode speichert den eingegebenen Wert in der Variable currentDokumentState. Man wähl den aktuellen Zustand (Wert von DokumentsStatus)
        // Man kann natürlich direkt einen Wert zuweisen ohne diesen Schritt also die Methode ist völlig unnötig XD.
        // static DokumentsStatus currentDokumentState = etwas
        static void StateSpeichern(DokumentsStatus wert) 
        {
            currentDokumentState = wert;
        }

        //5. Richtungen in einem Spiel
        //Erstelle eine Enum für Himmelsrichtungen: Nord, Ost, Süd, West.Verwende diese Enum, um die aktuelle Bewegungsrichtung eines Charakters zu
        //speichern und auszugeben.

        static Himmelsrichtung mainCharakter = Himmelsrichtung.Nord;
        enum Himmelsrichtung 
        {
        Nord,
        Ost,
        Süd,
        West
        }

    }
}
