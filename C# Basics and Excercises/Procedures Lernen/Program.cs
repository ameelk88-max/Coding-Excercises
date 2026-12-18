using System.Threading.Channels;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Procedures_Lernen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Aufgabe 1
            int[] numbers = {3,55,25,647457};
              Aufgabe01(numbers); 

            // Aufgabe 2
            //Aufgabe04(2);

          //  double num = Aufgabe08(100);
            //Console.WriteLine(num);
        }


        /*Aufgabe 1:
        Schreiben sie eine Prozedur, die einen Integer Array in einer Zeile ausgibt, jeder zahl eine breite von 4 Ziffern gibt, sie mit Bindestrichen voneinander trennt und am Ende einen Zeilenumbruch macht.
        */
        static void Aufgabe01(int[] array)
        {
            foreach (int x in array)
            {
                Console.Write($"{x,4}-"); // Schreibe alle Elemente des Arrays und halte mindestens 4 Einheiten Abstand
                //oder alternativer Befehl Console.Write (x.tostring().padleft(4)) 
            }
            Console.WriteLine(); // Zeilen Umbruch am Ende
        }
        /*Aufgabe 2
        Schreibe eine Prozedur, die eine integer zahl übergeben bekommt und sie als binärzahl ausgibt.*/

        static void Aufgabe02(int number)
        {
            // wenn Zahl /2 gleich 0 füge die erstellte  Liste 0 hinzu, sonst 1.
            // am Ende drehe die Liste um un schreibe alle Elemente der Liste
            List<int> Ergebnise = new List<int>();
            while (number != 0)
            {
                if (number % 2 == 0) // Teile durch 2 Wenn 0 übrig ist dann schreib 0 sonst 1
                {
                    Ergebnise.Add(0);
                }
                else { Ergebnise.Add(1); }

                number = number / 2;
            }
            Ergebnise.Reverse();
            foreach (int x in Ergebnise) { Console.Write(x); }
        }

        /*Aufgabe 3
        Schreibe eine Funktion, die eine integer zahl entgegennimmt und sie als binärzahl als String zurückgibt.
        */
        static string Aufgabe03(int number)
        {
            // wenn Zahl /2 gleich 0 füge dem  erstellten String 0 hinzu, sonst 1.
            // am Ende drehe die den String um un schreibe alle Elemente der Liste
            string Ergebnise = "";
            while (number != 0)
            {
                if (number % 2 == 0) // Teile durch 2 Wenn 0 übrig ist dann schreib 0 sonst 1
                {
                    Ergebnise += '0';
                }
                else { Ergebnise += '1'; }

                number = number / 2;
            }
            //// Strings sind immutable (Unveränderbar), deshalb muss man einen Neuen Wert zuweisen.
            // Ergebnise.Reverse().ToArray () weil 
            Ergebnise = new string(Ergebnise.Reverse().ToArray());
            foreach (var x in Ergebnise) { Console.Write(x); }
            return Ergebnise;
        }

        /*Aufgabe 4
        Schreibe eine Funktion die eine integer Zahl entgegennimmt und einen Integer Array mit der 
        länge der übergebenen Zahl erstellt und ihn mir Zufallszahlen befüllt um ihn dann zurück zu geben.
        */

        static int[] Aufgabe04(int länge)
        {
            int[] array = new int[länge]; // neues Array mit der Länge des Parameters
            Random rnd = new Random();
            for (int i = 0; i < länge; i++)
            {
                array[i] = rnd.Next(); // weise zufällige Werte zu
                Console.WriteLine(array[i]);
            }
            return array;
        }

        // Aufgabe 5 Erweitern sie die Funktion von Aufgabe 4 so,
        // dass die Funktion auch einen max und einen min wert entgegen nimmt und
        // diese beiden zahlen den minimalen zufallswert und den maximal vorkommenden zufallswert darstellen

        static int[] Aufgabe05(int länge, int randomMin, int randomMax)  // 2 züsätzliche Parameter für zufällige Zahlen
        {
            int[] array = new int[länge]; // neues Array mit der Länge des Parameters
            Random rnd = new Random();
            for (int i = 0; i < länge; i++)
            {
                array[i] = rnd.Next(randomMin, randomMax + 1); // weise zufällige Werte zwischen (min,max) zu
                Console.WriteLine(array[i]);
            }
            return array;
        }
        // Aufgabe 06: Schreiben sie eine Funktion, die Pfund in Kilo umrechnet.
        //1lbs = 0,453592kg ODER 1 kg = 2,20462lbs

        static double Aufgabe06(double kg)
        {
            Console.WriteLine(kg * 0.453592);
            return kg * 0.453592; // Umwandeln

        }

        // Aufgabe 07:Schreiben sie eine Funktion, die Pfund Sterling in Euro umrechnet.
        //GBP = 1,19 EUR
        static decimal Aufgabe07(decimal pfund) // decimal bei Geld benutzen
        {
            return pfund * 1.19m; // m  Notiz :für Decimal Zahlen Wichtig
        }

        // Aufgabe 08: Schreiben sie eine Funktion, die Fahrenheit in Celsius umrechnet.
        //(Fahrenheit - 32) * 5 / 9 = Celius
        // Beispiel: 100°F = 37,778°C

        static double Aufgabe08(double Fahrenheit)
        {
            return (Fahrenheit - 32) * 5 / 9;
        }

        //Aufgabe 09: Schreiben sie eine Funktion die Celsius in Fahrenheit umrechnet. 
        //Celsius* 9 / 5 + 32 = Fahrenheit
        //  Beispiel: 100°C = 212°F

        static double Aufgabe09(double celsius)
        {
            return celsius * 9 / 5 + 32;
        }

        // Schreiben sie eine Prozedur, die einen Wert, Wechselkurs und Name der Zielwährung entgegennimmt
        // und diese auf der Konsole ausgibt

        static void Aufgabe10(double wert, double wechselkurs, string Zielwährung)
        {
            double ergebnis = wert * wechselkurs;
            Console.WriteLine(ergebnis + " " + Zielwährung);
        }

        //Schreiben sie eine Funktion, die über die Größe und das Gewicht den BMI berechnet.
        //BMI = Gewicht (in kg) / Größe (in m) ²

        static double Aufgabe11(double gewicht, double größe)
        {
            return gewicht / größe;
        }

        //Schreiben sie eine Prozedur, die anhand ihres BMIs eine Gewichtskategorie ausgibt
        //(z.B. „Untergewicht“ unter 18.5, „Normalgewicht“ 18.5-24.9, „Übergewicht“ 25.0-29.9, …)

        static void Aufgabe12(double BMI)
        {
            if (BMI < 18.5) { Console.WriteLine("Untergewicht"); }
            else if (BMI == 18.5) { Console.WriteLine("Normalgewicht"); }
            else Console.WriteLine("Übergewicht");
        }
        //Schreiben sie eine Funktion, die einen Array von Strings entgegennimmt und
        //einen zufälligen Wert aus dem Array ausgibt

        static string Aufgabe13(string[] array)
        {
            int index = Random.Shared.Next(0, array.Length);
            Console.WriteLine(array[index]);
            return array[index];
        }

        //Schreiben sie einen Namensgenerator, einer Prozedur, die aus einer Liste von Vornamen zufällig einen auswählt und aus
        //einer Nachnamensliste einen zufälligen auswählt und sie auf der Konsole ausgibt.

        static void Aufgabe14(List<string> names)
        {
            int index = Random.Shared.Next(0, names.Count);
            Console.WriteLine(names[index]);
        }
    }




}

