namespace Matrix__2D_Array_
{
    internal class Program   
    {
        
        //Matrix Lernene
        static void Main(string[] args)
        {
            /*test call by value and Call by Rereference Aufgabe: 5
            int zahl = 10;
            callByValueTest(zahl);
            Console.WriteLine(zahl);
            callByReferenceTest(ref zahl);
            Console.WriteLine(zahl);
            */

            // Aufgabe 6:
            



            int[,] test = MxNMatrixInitialisieren();
            ZeigeBestimmteMxNMatrix(test);
            NxMNatrixMIt10Multiplizieren(test);
            MxNMatrixAusgeben(test);
        }

     /*Aufgabe 1:
     Schreiben Sie zunächst eine Prozedur, welche folgende Ausgabe auf dem Bildschirm anzeigt. Die Verwendung eines Arrays ist zunächst nicht vorgesehen!
     Die ausgegebene Tabelle ist eine quadratische  NxM-Matrix 
     (sprich: N kreuz M Matrix) mit 10 Spalten und 10 Zeilen.
     Ihre Prozedur erhält den Namen: ZeigeZahlenQuadrat. 
     */
        static void ZeigeZahlenQuadrat() 
        {
            int zeilenAnzahl = 10;
            int spaltenAnzahl = 10;
            // Zwei for Loops eine checkt Zeilen und die andere checkt Spalten
            for (int i=0; i<spaltenAnzahl; i++) 
            {
                Console.WriteLine();
                for (int j = 0; j < zeilenAnzahl; j++) 
                {
                    Console.Write(i);
                }
            }
        }

     /*Aufgabe 2:
     Schreiben Sie eine weitere Prozedur, mit dem Namen: ZeigeXMalZahlenQuadate, welche durch Eingabe einer Zahl erlaubt, die Ausgabe aus Aufgabe 1 mehrfach darzustellen. 
     Für die Zahlen 2 und 3 ergeben sich folgende Ausgaben: 
     */
      static void ZeigeXMalZahlenQuadate(int wiederholungund)
      {
            int zeilenAnzahl = 10;
            int spaltenAnzahl = 10;
            // Zwei for Loops eine checkt Zeilen und die andere checkt Spalten
            for (int w = 0; w < wiederholungund; w++) 
            { 
              for (int i = 0; i < spaltenAnzahl; i++)
              {
                 Console.WriteLine();
                 for (int j = 0; j < zeilenAnzahl; j++)
                 {
                    Console.Write(i);
                 }
              }
                Console.WriteLine("\n");
            }
        }
     /*Schreiben Sie eine Prozedur mit dem Namen MxNMatrixInitialisieren, welche eine Matrix wie in Aufgabe 1 in eine Variable, geeigneten Typs schreibt.
     Schreiben Sie eine weitere Prozedur mit dem Namen: MxNMatrixAusgeben, mit der Sie die Werte der Matrix aus der Variablen auslesen und auf dem Bildschirm ausgeben.
     */
     //Matrix Initialisieren
       static int[,] MxNMatrixInitialisieren() // Eine Methode die 2 D Array zurück gibt
       {
            int[,] matrix = new int[10,10]; // erstelle ein Array mit 10 Zeilenlänge und 10 Spaltenlänge

            for (int zeile = 0; zeile< matrix.GetLength(0); zeile++) // bestimmt Position der Zeile
            {
             
                for (int spalte =0; spalte<matrix.GetLength(1); spalte++) // bestimmt position der Spalte
                {
                    matrix[zeile, spalte] = spalte; // an der (x,y) Position wobei x = Zeile und y = Spalte ändere den Wert zu Spalte (weil ich 10 Zahlen brauche passen die Werte von Spalte hier) 
                }
            }
            return matrix;
       }
     // Matrix Ausgabe
      static void MxNMatrixAusgeben(int[,] a) // nimmt 2d Array parameter und lies aller Werte aus
      {
            for(int spalte = 0; spalte < a.GetLength(0); spalte++) //bestimmt Zeilen Position
            {
                Console.WriteLine();
                
                for(int zeile = 0; zeile < a.GetLength(1); zeile++)  //Spalten Position
                {
                    Console.Write(a[zeile,spalte]); // checkt Zeile für Zeile
                }
            }
      }
     /*Aufgabe 4:
     Schreiben Sie eine Prozedur mit dem Namen: NxMNatrixMIt10Multiplizieren, welche jedes Element der Matrix mit 10 multipliziert. Voraussetzung für den korrekten Ablauf Ihrer Prozedur ist eine existierende MxMMatrix, wie die aus Aufgabe 3.
     Für die Ausgabe verwenden Sie bitte die Prozedur: MxNMatrixAusgeben*/
        static void NxMNatrixMIt10Multiplizieren(int[,] a) 
        {
            for (int spalte = 0; spalte < a.GetLength(0); spalte++) //bestimmt Zeilen Position
            {
                for (int zeile = 0; zeile < a.GetLength(1); zeile++)  //Spalten Position
                {
                    a[zeile, spalte] *= 10; // Multipliziere alle Elemente Mit 10 
                }
            }
        }
     /*Aufgabe 5:
     Recherchieren Sie bitte, was unter einem Prozedur– oder Funktionsaufruf oder Methodenaufruf 
     per Referenz oder aber einem Aufruf per Wert auf sich hat! 
     Die englischen Begriffe dazu sind: call by value oder call by reference. 
     Überlegen Sie sich, wann Aufrufe per value und wann welche per reference sinnvoll sind! 
     Prüfen Sie bitte, wie call by reference und call by value */

        static void callByValueTest(int number) // call by value 
        {
            number = 88; // wird nur lokal gespeichert und speichert nicht die originale Variable
        }

        static void callByReferenceTest(ref int number) // call by reference
        {
            number = 88;
        }
        /*Aufgabe 6:
        Schreiben Sie eine Prozedur mit dem Namen: SchreibeZahlInMxNMatrix, welcher Sie eine MxNMatrix
        und eine Zahl als Argument übergeben. Sinn dieser Prozedur ist es sämtliche Elemente/Felder
        der Matrix mit der übergebenen Zahl zu belegen und in die Variable matrix_1 zu schreiben.
        Prüfen Sie Ihr Ergebnis, indem Sie eine neue Prozedur mit dem Namen: ZeigeBestimmteMxNMatrix schreiben,
        welche eine MxNMatrix als Argument akzeptiert. Auf der rechten Seite sehen Sie den Inhalt einer MxN-Matrix,
        welche vorher mit der Prozedur SchreibeZahlInMxNMatrix und der Zahl 8 erzeugt worden ist.
        */
        //Teil 1
       static int[,] bb;
      static void SchreibeZahlInMxNMatrix(int[,] zahl, int a) //ersetze alle Elemente des Arrays duch a
      {
            bb = new int[zahl.GetLength(0), zahl.GetLength(1)]; // bekommt die gleiche Länge wie das angegebene Array
         for (int spalte=0; spalte< zahl.GetLength(1); spalte++) 
         {
            for (int zeile = 0; zeile < zahl.GetLength(0); zeile++) 
            {
                bb[zeile, spalte] = a; // ersétze alle Elemente durch a
            }
         }
      }
        // Teil 2
        static void ZeigeBestimmteMxNMatrix(int[,] matrix)
        {
            // Alle Zeilen durchlaufen
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                // Alle Spalten durchlaufen
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    // Element ausgeben
                    Console.Write(matrix[i, j] + " ");
                }

                // Nach jeder Zeile einen Zeilenumbruch machen
                Console.WriteLine();
            }
        }
    }
}
