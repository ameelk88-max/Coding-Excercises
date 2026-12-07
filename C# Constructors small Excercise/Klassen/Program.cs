using System.Runtime.ConstrainedExecution;

namespace Klassen
{
    internal class Program
    {


        static void Main(string[] args)
        {
            Papier papiier1 = new Papier();
            papiier1.Info();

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






}
