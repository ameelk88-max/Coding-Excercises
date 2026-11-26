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
            string[] wordsPool = {"Pizza", "Snow", "Tiger", "Ananas"}; // Wörter aus denen der Rechner eines zufällig auswählt
            Random rnd = new Random();
            int randomIndex = rnd.Next(0, wordsPool.Length-1);
            string gesuchtesWort = wordsPool[randomIndex];
            bool gewonnen = false;
            bool rightGuess = false;

            string[] leeresCopy = new string[gesuchtesWort.Length]; // mach array mit gleicher Gößer von gesuchtesWort
            int indicator = 0;
            while (gewonnen == false) 
            {
                Console.WriteLine("Geben Sie einen Buchstaben ein");
                char guess = Console.ReadKey(true).KeyChar;

                for (int i = 0; i <gesuchtesWort.Length; i++) 
                {
                  if (guess == gesuchtesWort[i]) 
                  {
                        rightGuess = true;
                        break;
                  }
                }
                 if (rightGuess) 
                 {
                   
                 }
            }

            
           

        }



    }
}
