using System.Linq.Expressions;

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
            BisZwanzig();
            ZufallArray(newArray);
            SUMArray(newArray);
        }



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
                Random random = new Random();
                a[i] = random.Next(1, 21);
            
            }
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

    }
}
