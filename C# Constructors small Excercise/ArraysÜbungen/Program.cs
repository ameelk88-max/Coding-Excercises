using System.Linq.Expressions;
using System.Runtime.ConstrainedExecution;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ArraysÜbungen
{
    /*Aufgabe 1:
    Erstellen Sie ein Programm, welches einen Array auf der Basis von integer in der Größe von 20 enthält.
    Füllen Sie den Array mit den Werten 0-19 und geben Sie die Werte aus
    Füllen Sie den Array mit den Werten 1-20 und geben Sie die Werte aus
    Füllen Sie den Array mit den Potenzen zur Basis 2 und geben Sie die Werte aus
    Füllen Sie den Array mit dem Quadrat der Werte und geben Sie die Werte aus
    Füllen Sie den Array mit Zufallswerten zwischen 1 und 20, sortieren Sie den Array in aufsteigender/absteigender Richtung   und geben Sie je die Werte aus
    Bestimmen Sie die Summe der Werte innerhalb Ihres Arrays*/

 
    internal class Program
    {
        public static int[] newArray;
        static void Main(string[] args)
        {
            
           /* int[] Zahlen = { 3,45,6,6,7,4,2,34,5,5};
            array03(Zahlen); */
            
            /*int[] numbers = { 5, 4, 3, 2, 1, 9, 8, 7, 6, 0 };
            Aufgabe4C(numbers,3,4);*/

            
        }
        
        // Methoden der Aufgabe 1

        // Fülle den Array mit den Werten 0-19 und geben Sie die Werte aus
        public static void BisNeunzehn()
        {
            newArray = new int[20];
            for (int i = 0; i < newArray.Length; i++)
            {
                newArray[i] = i;
            }
            // gib alle Zahlen, die im angegebenen Array aus
            foreach (int number in newArray)
            {
                Console.Write(number + " ");
            }
        }
        // Fülle den Array mit den Werten 1-20 und geben Sie die Werte aus
        public static void BisZwanzig()
        {
            newArray = new int[20];
            for (int i = 0; i < newArray.Length; i++)
            {
                newArray[i] = i + 1;
            }
            // gib alle Zahlen, die im angegebenen Array aus
            foreach (int number in newArray)
            {
                Console.Write(number + " ");
            }
        }

        // schreibe alle Potenzen zur Basis 2 in einen Array
        public static void PotenzZurBasis2()
        {
            newArray = new int[20];
            // berechne die Potenz zur Basis 2 und speichere den neuen Wert
            for (int i = 0; i < newArray.Length; i++)
            {
                int temp = (int)(Math.Pow(2, i));
                newArray[i] = temp;
            }
            // gib alle Zahlen, die im angegebenen Array aus
            foreach (int number in newArray)
            {
                Console.WriteLine(number + " ");
            }
        }

        //Gib alle Quadrat Zahlen eines ausgewählten Array
        public static void QuadratArray(int[] a)  // nimmt ein Array als Parameter
        {
            // berechne den Quadrat aller Zahlen im angegebenen Array und speichere den neuen Wert
            for (int i = 0; i < a.Length; i++)  
            {
                a[i] *= a[i];
            }
           foreach(int number in a)  // gib alle Zahlen, die im angegebenen Array aus
            {
                Console.WriteLine(number);
            }
        
        }

        // Fülle den Angegebenen Array mit zufälligen Werten aus, die zwischen 1 und 20 sind
        public static void ZufallArray(int[] a) 
        {
            // fülle oder ersetze aller Werte des Arrays, durch Zufällige Werte von 1 bis 20
            for (int i = 0; i < a.Length; i++) 
            {
                Random random = new Random(); // instanziere Objekt von der Klasse Random, um Zufallszahlen erzeugen zu können
                a[i] = random.Next(1, 21);
            }
            a.Sort();  // sortiere den Array in aufsteigender Richtung
            // schreibe die neuen Werte
            foreach (int number in a) 
            {
                Console.WriteLine(number);
            }
        }
        // Berechne die Summe aller Zahlen eines Arrays
        public static void SUMArray(int[] a) 
        {
            int result = 0;
            // Berechne die Summe alle Zahlen
            for (int i = 0; i < a.Length; i++)
            {
                result += a[i]; // Zum leeren Ergebnis alle Werte addieren
            }

            //schreib Antwort
            Console.WriteLine(result);
        }

    /*Aufgabe 2:
    Belegen Sie ein Array der Größe 6 mit Zufallszahlen zwischen 1 und 6. 
    Ermitteln Sie die Summe der Zahlen im Array und geben Sie diese auf den Bildschirm aus
    Ermitteln Sie den Mittelwert und geben Sie diesen auf den Bildschirm aus
    Ermitteln Sie die kleinste Zahl im Array und geben Sie dies auf den Bildschirm aus
    Ermitteln Sie die größte Zahl und geben Sie dies auf den Bildschirm aus

    Tip: Belegen Sie den Array zunächst mit Ihnen bekannten Werten, um Teilaufgabe b, c und d leichter überprüfen zu können!*/

        public static void Aufgabe2() 
        {
            int[] array = new int[6]; // Array mit 6 Length erstellt
            Random rnd = new Random();
         // Gib dem Array 6 zufällige Zahlen im Bereich(1-6)
            for(int i =0; i < array.Length; i++) 
            {
                array[i] = rnd.Next(1, 7);
                Thread.Sleep(5); // kurz warten, um die Zahlen wirklich zufällig zu generieren
            }
            // Berechne Die Summe aller Elemente des Arrays und gib sie aus
            int summe = 0;
            for(int i = 0; i < array.Length; i++) 
            {
                summe += array[i]; 
            }
            Console.WriteLine("Die Summe der Elemente des Arrays is " + summe);
            // MittelWert berechnen
            float mittelwert = (float)summe / array.Length; // ich habe schon die Summe gerechnet also muss ich nur durch Anzahl der Elemente des Arrays noch teilen
            Console.WriteLine("Der Mittelwert =" + mittelwert);
            // Kleinste Zahl ermitteln. Ich kann einfach das Array sortieren und das erste Wert (mit 0 Index) auslesen
            Array.Sort(array);
            Console.WriteLine("Das kleintse Element ist " + array[0]);
            // Größte Zahl ermitteln. Das Array absteigen sortieren, dann den ersten Wert ausgeben
            Array.Reverse(array);
            Console.WriteLine("Das gößte Zahl is " + array[0]);
        }


        /*Aufgabe 3
        Entwickeln Sie ein Programm welches folgende Struktur: 
        array of integer/int[] = {5,4,3,2,1,9,8,7,6,0}; zunächst erzeugt und danach modifiziert! 
        Die Modifikation tauscht genau dann zwei aufeinanderfolgende Zahlen miteinander aus, wenn die nachfolgende Zahl kleiner als die vorherige ist. 
        z.B. 5,4 soll zu 4,5 werden - jedoch 1,9 bleibt bestehen, da 1 kleiner als 9 ist!
        Lösen Sie evtl. auftretende „Phänomene“, welche durch Überschreiten der Array-Grenzen auftreten. Scheuen Sie nicht davor zurück jeden einzelnen Schritt auf einem Zettel zu notieren. Geben Sie Ihr Ergebnis auf dem Bildschirm aus
        Wenn das Programm einwandfrei läuft, lassen Sie Ihre Routine aus a) und b) genau 10 Mal hintereinander laufen (in einer Zählschleife) und betrachten Sie Ihr Ergebnis. 
        d) Schreiben Sie Ihr Programm so um, sodaß diesmal die Zahlen getauscht werden, wenn die zweite Zahl größer als die erste ist. Also: 5,4 bleibt bestehen - jedoch 1,9 wird zu 9,1
        e) Lassen Sie auch diese Routine 10x durch eine Zählschleife iterieren. Wie lautet Ihr Ergebnis?
        f) Kommentieren Sie Ihren bislang geschriebenen Source-Code aus und entwickeln Sie, auf Basis Ihres vorangegangenen, ein Programm, welches die Zeichenkette:”Mohrhuhn4Ever” ähnlich wie in Teilaufgabe a), b) und c) behandelt. Wie sieht Ihr Ergebnis aus?

        Tip: Machen Sie sich auf einem Blatt Papier klar, welchen Zweck der Algorithmus verfolgt! Starten Sie zunächst mit den Zahlen 5,4,3,2,1,9,8,7,6,0. Spielen Sie Teil a) systematisch durch. Wiederholen Sie Teil a) auf Ihrem Ergebnis! Was beobachten Sie?
        */
        static void Aufgabe3()
        {
            // a), b), c): Zahlen aufsteigend sortieren
            int[] numbers = { 5, 4, 3, 2, 1, 9, 8, 7, 6, 0 };

            for (int zähler = 0; zähler < 10; zähler++) // wiederhole Schleife 10 Mal
            {
                for (int i = 0; i < numbers.Length - 1; i++)
                {
                    if (numbers[i] > numbers[i + 1]) // Tausche zwischen Zahlen
                    {
                        int temp = numbers[i]; 
                        numbers[i] = numbers[i + 1];
                        numbers[i + 1] = temp;
                    }
                }
                //Ausgabe
                foreach (int a in numbers)
                {
                    Console.Write(a + " ");
                }
                Console.WriteLine();
            }


            // d), e): Zahlen absteigend sortieren
            numbers = new int[] { 5, 4, 3, 2, 1, 9, 8, 7, 6, 0 }; 

            for (int zähler = 0; zähler < 10; zähler++) // 10 Mal laufen lassen
            {
                for (int i = 0; i < numbers.Length - 1; i++)
                {
                    if (numbers[i] < numbers[i + 1]) //Zahlen neu Sortieren nach a < b
                    {
                        int temp = numbers[i];
                        numbers[i] = numbers[i + 1];
                        numbers[i + 1] = temp;
                    }
                }
                //Ausgabe
                foreach (int a in numbers)
                {
                    Console.Write(a + " ");
                }
                Console.WriteLine();
            }


            // f): Zeichenkette aufsteigend sortieren
            char[] letters = "Mohrhuhn4Ever".ToCharArray();

            for (int zähler = 0; zähler < 10; zähler++)
            {
                for (int i = 0; i < letters.Length - 1; i++)
                {
                    if (letters[i] > letters[i + 1])
                    {
                        char temp = letters[i];
                        letters[i] = letters[i + 1];
                        letters[i + 1] = temp;
                    }
                }

                foreach (char a in letters)
                {
                    Console.Write(a);
                }
                Console.WriteLine();
            }

        }
        /*
    Aufgabe 4 !vorsicht hier brauchen wir noch Methoden !
    Programmieraufgabe: Der QuickSort-Algorithmus (Teile und herrsche)
    Ausgangslage
    Entwickeln Sie ein C#-Programm, welches das folgende Array erzeugt und danach modifiziert:
    int[] zahlen = { 5, 8, 1, 3, 9, 2, 7, 4, 6 };
    a) Das Fundament: Die Partitionierung (Aufteilen)
    Bevor wir rekursiv werden, bauen wir den Kern des Algorithmus. Ziel ist es, das Array anhand eines Pivot-Elements (einem "Ankerwert") aufzuteilen. Wir wählen als Pivot immer das letzte Element des aktuellen Bereichs.
    Wählen Sie das letzte Element (6) als Pivot.
    Erstellen Sie eine Routine, die den Bereich von links nach rechts durchläuft.
    Die Modifikation: Jede Zahl, die kleiner oder gleich dem Pivot (6) ist, wird nach links getauscht. Jede Zahl, die größer ist, wandert nach rechts.
    Am Ende des Durchlaufs wird das Pivot-Element selbst an die richtige Stelle dazwischen getauscht.
    Ergebnis dieses Schritts: Alle Zahlen links vom Pivot sind kleiner als 6, alle Zahlen rechts davon sind größer. (z.B. 5, 1, 3, 2, 4, [6], 7, 9, 8)
    */
        static void Aufgabe4() 
        {
            int[] zahlen = { 5, 8, 1, 3, 9, 2, 7, 4, 6 }; //erzeuge Array
            //a
            int pivot = zahlen[zahlen.Length-1]; // Letzten Wert dex Arrays anhand der Index auswählen 
          
            int grenze = 0; // Grenze markieren
            for (int i =0; i<zahlen.Length-1; i++) // für jedes Element außer dem letzten einmal laufen
            {
                // Wenn die Zahl kleiner als der Pivot, tausche sie mit der Zahl an der Stelle der Grenze ud erhöhe Grenze um 1
                if (zahlen[i] <= pivot) 
                {
                    int temp = zahlen[i];  // den Wert temporär speichern
                    zahlen[i] = zahlen[grenze];//Tausche die Position mit dem Grenzwert
                    zahlen[grenze] = temp;
                    grenze++;
                }
            }
                // Jetzt muss noch die Position des Pivots geändert. 
                zahlen[zahlen.Length - 1] = zahlen[grenze];
                zahlen[grenze] = pivot;

                foreach(int x in zahlen)
                { Console.Write(x +" "); }
            
        }
    /*Aufgabe 4b) Umgang mit den Array-Grenzen (Index-Absicherung)
    Da QuickSort im Verlauf der Aufgabe immer kleinere Teilstücke des Arrays sortieren muss, dürfen wir nicht mehr starr von 0 bis zur Gesamtlänge laufen.
    Schreiben Sie Ihre Routine aus a) so um, dass sie zwei Variablen akzeptiert: links (Startindex des Bereichs) und rechts (Endindex des Bereichs).
    Achten Sie penibel darauf, dass Ihre Schleifen- und Tauschindizes niemals links unterschreiten oder rechts überschreiten (Vermeidung der IndexOutOfRangeException).
    Geben Sie das Array nach diesem ersten "Aufteilen" auf dem Bildschirm aus*/

        static void Aufgabe4B() 
        {
            int[] zahlen = { 5, 8, 1, 3, 9, 2, 7, 4, 6 }; // Array zurücksetzen
             
            //Start-und Endindex auswählen
            int startindex = 2;
            int Endindex = 4;
            int pivot = zahlen[Endindex]; // Letzten Wert dex Arrays anhand der Index auswählen
            int grenze = 0;
            for(int i=startindex; i<Endindex; i++) 
            {
            // Wenn die Zahl kleiner als der Pivot, tausche sie mit der Zahl an der Stelle der Grenze ud erhöhe Grenze um 1
                if (zahlen[i] <= pivot)
                {
                    int temp = zahlen[i];  // den Wert temporär speichern
                    zahlen[i] = zahlen[grenze];//Tausche die Position mit dem Grenzwert
                    zahlen[grenze] = temp;
                    grenze++;
                }
            }
            // Jetzt muss noch die Position des Pivots geändert. 
            zahlen[zahlen.Length - 1] = zahlen[grenze];
            zahlen[grenze] = pivot;

            foreach (int x in zahlen)
            { Console.Write(x + " "); }
        }
        /* Aufgabe 4 c) Der Sprung in die Rekursion(Die Zählschleife wird ersetzt)
      Beim BubbleSort haben wir eine 10x Zählschleife genutzt.Bei QuickSort nutzen wir stattdessen die Rekursion(eine Methode, die sich selbst aufruft), um die Teilstücke zu sortieren.
      Verpacken Sie Ihre Logik aus a) und b) in eine Methode QuickSort(int[] arr, int links, int rechts).
      Nachdem die Partitionierung(Schritt a) fertig ist, liefert sie die endgültige Position des Pivot-Elements zurück(nennen wir sie pivotIndex).
      Der rekursive Aufruf: Rufen Sie in der Methode sich selbst zweimal auf:
      Einmal für den linken Teil: QuickSort(arr, links, pivotIndex - 1);
      Einmal für den rechten Teil: QuickSort(arr, pivotIndex + 1, rechts);
      Die Abbruchbedingung: Die Methode darf sich nur dann selbst aufrufen, wenn links<rechts ist(also das Teilstück mindestens zwei Zahlen enthält).
      Lassen Sie das Programm laufen.Wie lautet Ihr Ergebnis auf dem Bildschirm?*/
        static void Aufgabe4C(int[] arr, int links, int rechts) 
        {
            int pivot = arr[rechts];
            int grenze = links;
            
            for(int i =links; i < rechts; i++) 
            {
                // Wenn die Zahl kleiner als der Pivot, tausche sie mit der Zahl an der Stelle der Grenze ud erhöhe Grenze um 1
                if (arr[i] <= pivot)
                {
                    int temp = arr[i];  // den Wert temporär speichern
                    arr[i] = arr[grenze];//Tausche die Position mit dem Grenzwert
                    arr[grenze] = temp;
                    grenze++;
                }
            }
            // Jetzt muss noch die Position des Pivots geändert.
            arr[arr.Length - 1] = arr[grenze];
            arr[grenze] = pivot;

            foreach (int x in arr)
            { Console.Write(x + " "); }
            Console.WriteLine();
            int pivotIndex = grenze; //  liefert sie die endgültige Position des Pivot-Elements

            Aufgabe4C(arr, links, pivotIndex - 1);
            Aufgabe4C(arr, pivotIndex+1, rechts);
        }

     /*  
     d) Die Umkehrung: Absteigend sortieren
     Schreiben Sie Ihr Programm (die Partitionierung aus Schritt a) so um, dass das Array am Ende absteigend (von groß nach klein) sortiert ist.
     Die Änderung: Diesmal sollen die Zahlen so aufgeteilt werden, dass alle Werte, die größer oder gleich dem Pivot-Element sind, nach links wandern, und die kleineren nach rechts.
     e) Der finale Test der absteigenden Rekursion
     Lassen Sie auch diese modifizierte Routine rekursiv über das Array laufen.
     Wie lautet das finale Ergebnis auf dem Bildschirm für das Start-Array { 5, 8, 1, 3, 9, 2, 7, 4, 6 }?
     */


     /* Programmieraufgaben
     array01
     Entwickeln Sie ein Programm, um die Namen aller Teilnehmer Ihrer Klasse über die
     Tastatur zu erfassen und in einem Array abzulegen.Anschließend sollen die Werte der
     Liste am Monitor angezeigt werden*/

        static void array01() 
       {
            Console.WriteLine("Geben Sie Anzahl der Teilnehmer der Klasse ein");
            int anzahl = Convert.ToInt32(Console.ReadLine()); // Anzahl der Teilnehmer speichern
            string[] alleTeilnehmer = new string[anzahl]; // array erstellen mit Länge der Anzahl der Teilnehmer

            for(int i= 0; i< alleTeilnehmer.Length; i++) //wiederhole für jeden Teilnehmer einmal
            {
                Console.WriteLine($"Schreiben Sie den Namen vom Teilnehmer {i+1}");
                string temp = Console.ReadLine(); // Namen lesen
                alleTeilnehmer[i] = temp; // Speichere die eingegebenen Namen im Array
            
            }
            Console.WriteLine("Alle Teilnehmer sind");
            foreach(string x in alleTeilnehmer) { Console.WriteLine(x); } //Ausgabe
       }
     /*
    array02
    Entwickeln Sie ein Programm, das die Zeichen 'a' und 'A' in einem Array 'Text' zählt.
    Natürlich müssen Sie das Array durch Tastatureingaben vorher entsprechend füllen.
    Länge des Textes oder Arrays mit: .Length
    Sie können auch ein String statt eines Arrays nutzen
    (Ein String ist ein Array aus Chars)
    Erweiterung:
    Lassen Sie den Nutzer entscheiden, welche Buchstaben gesucht werden sollen
     */
         static void array02() 
         {
            Console.WriteLine("Schreiben Sie etwas");
            string test = Console.ReadLine(); // text Eingabe Speichern
            int zähler = 0;

            foreach (char x in test)  // für jedes Element im Text erhöhe zähler um 1, falls das Element a oder A ist
            {
             if (x == 'a' || x == 'A') { zähler++; }
            }
            Console.WriteLine(zähler);  
         }
     /*array03
    Schreiben Sie ein Programm, das Duplikate aus einem Array entfernt und ein neues
    Array ohne Duplikate erstellt.*/
      static void array03<T>(T[] arr ) //Generische Methode (Daten typ wird erst beim Aufruf der Mthode festgestellt), weil Typ des Arrays nicht erwähnt wurde
      {
            T[] newVersion = new T[arr.Length]; // neuen Array mit der gleichen Länge erstellen

            int Count = 0;

        for(int i = 0; i < arr.Length; i++) 
        {
         bool vorhanden = false; // Variable um zu prüfen, ob das Element schon im neuen Array existiert   

                for (int j = 0; j<Count; j++) 
                {
                    if (EqualityComparer<T>.Default.Equals(arr[i], newVersion[j])) // wenn das Element in beiden Arrays ist
                    {
                        vorhanden = true;// es gibt Wiederholung
                        break;//fann brich die innere Schleife, weil wir eine Wiederholung haben 
                    }
                }
                if (vorhanden == false) // wenn das Element einzigartig ist füge ihm das neue Array hinzu
                {
                    newVersion[Count] = arr[i];
                    Count++;// Stelle bei dem neuen Array
                }
        }

            // neues Array mit der Richtigen Länge erstellen
            T[] noDuplikate = new T[Count]; // Count weil sie die Anzahl der geänderten Elemente bei newversion darstellt 

            for (int i = 0; i < Count; i++) 
            {
                noDuplikate[i] = newVersion[i];
            }

            foreach (T x in noDuplikate) 
            {
                Console.Write(x + " ");
            }
      }

    /*array04
    Erstellen Sie ein Programm „Hang-Man“: Ein Wort wird in einem Array gespeichert,
    welches der Computer zufällig generiert. Hier können sie ein Array aus Beispielwörtern
    erstellen, woraus der Computer eine zufällige Wahl trifft. Der Nutzer gibt nun einen
    Buchstaben ein. Nach jeder Eingabe wird der Rateerfolg angezeigt.
    Beispiel:
    Eingabe: a -a--
    Eingabe: u -au-
    Eingabe: s -aus
    Eingabe: m maus*/


    }
}
