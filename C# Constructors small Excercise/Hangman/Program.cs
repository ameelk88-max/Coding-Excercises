namespace Hangman
{
    internal class Program
    {
     /*Erstellen Sie ein Programm „Hang-Man“: Ein Wort wird in einem Array gespeichert,
     welches der Computer zufällig generiert. Hier können sie ein Array aus Beispielwörtern
     erstellen, woraus der Computer eine zufällige Wahl trifft. Der Nutzer gibt nun einen
     Buchstaben ein. Nach jeder Eingabe wird der Rateerfolg angezeigt.
     Beispiel:
     Eingabe: a -a--
     Eingabe: u -au-
     Eingabe: s -aus
     Eingabe: m maus*/
        
        static void Main(string[] args)
        {
            string[] wordsPool = {"Pizza", "Ananas", "Fußball", "Cappuccino", "Planet", "Auto"}; // Wörter aus denen der Rechner eines zufällig auswählt
            Random rnd = new Random();
            int randomIndex = rnd.Next(0, wordsPool.Length-1); // zufälliges Wort auswählen
            string gesuchtesWort = wordsPool[randomIndex];
            bool gewonnen = false;
            bool rightGuess = false;

            char[] leeresCopy = new char[gesuchtesWort.Length]; // mach array mit gleicher Gößer von gesuchtesWort
            int indicator = 0; // zeigt die richtige Stelle der Arrays bei Schleifen
            int versuchsN = 0;
            // Fülle das Array mit dem Zeichen "-"
            for (int i = 0; i < leeresCopy.Length; i++) 
            {
                leeresCopy[i] = '-';
            }
            
            foreach(var x in leeresCopy) { Console.Write(x); }
            Console.WriteLine($"\nDas Wort beteht aus {leeresCopy.Length} Buchstaben."); // Schreib Anzahl der Buchstaben


              while (gewonnen == false) 
              {
                rightGuess = false;
                versuchsN++;
                Console.WriteLine($"dein {versuchsN} Versuch");
                Console.WriteLine("Geben Sie einen Buchstaben ein");
                char guess = Console.ReadKey(true).KeyChar;

                for (int i = 0; i <gesuchtesWort.Length; i++) 
                {
                  if (guess == char.ToLower(gesuchtesWort[i]))  // vergleiche Eingabe mit allen Buchstaben im haupt Wort und achte nicht auf große Buchstaben
                  {
                        rightGuess = true;
                        break;
                  }
                }
                 if (rightGuess) // falles du richtig geraten hast
                 {
                    // Wenn Antwort mit Eingabe übereinstimmen, ändere das entsprechende Element bei leeresCopy
                    foreach (char x in gesuchtesWort) 
                    {
                      if (char.ToLower(x) == char.ToLower( guess))  // 
                      {
                            leeresCopy[indicator] = guess;
                        
                      }
                        indicator++; // zeig auf die gleiche Stelle bei gesuchtesWort und leeresCopy
                    }
                    indicator = 0;
                    Console.WriteLine("Richtige Antwort!\nAktuelles Wort:");
                    foreach(char x in leeresCopy){ Console.Write(x); } // Schreib den aktuellen Zustand des Worts
                    Console.WriteLine();
                 }
                   else 
                   {
                    Console.WriteLine("Falsche Antwort. Versuchen Sie es nochmal");
                   }
              }

            
           

        }



    }
}
