using ConsolemusterAufgaben;
using System.ComponentModel.Design;

namespace Consolemuster_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Consolemuster_2.Muster02b();
        }
        //1.Das Plus / Kreuz im Rechteck
        //Ziel: Erstelle ein Rechteck (z. B. 11x11 Zeichen) aus Punkten (.). Genau in der mittleren Zeile und in der mittleren Spalte soll
        //ein Kreuz aus Plus-Zeichen (+) gezeichnet werden.Hinweis: Nutze if-Bedingungen, die prüfen, ob die aktuelle Zeile oder Spalte
        //exakt die Mitte ist.

        // ich brauche bei der ersten und letzten Zeile 11 Punkte bei dem Rest nur 2 (index[0] und index[end])
        static void Rechteck()
        {
            for (int i = 0; i < 11; i++)  // checkt jede Zeile
            {
                for (int j = 0; j < 11; j++) // checkt jede Ziffer
                {
                    if (i != 0 && i != 10) // Weil nur die erste und Letzte Zeile 11 Punkte enthalten sollen
                    {
                        if (i == 11 / 2 && j == 11 / 2) Console.Write('+'); // Kreuz Zeichnen ganz in der Mitte
                        else if (j == 0 || j == 10) Console.Write('.');
                        else { Console.Write(' '); }
                    }
                    else
                    {
                        Console.Write('.');
                    }
                }
                Console.WriteLine();
            }

        }
        //2.  Das große X (Die Diagonalen)
        //Ziel: Erstelle ein quadratisches Rechteck (z. B. 12x12). Die Fläche besteht aus Leerzeichen oder Punkten.
        //Zeichne mit dem Buchstaben X die beiden Hauptdiagonalen von Ecke zu Ecke.Hinweis: Die erste Diagonale
        //liegt dort, wo x == y gilt. Finde die Formel für die zweite Diagonale, die von rechts oben nach links unten verläuft.

        static void Aufgabe02()
        {
            for (int i = 0; i < 12; i++)
            {
                for (int j = 0; j < 12; j++)
                {
                    if (i == j && i != 0 && i != 11) { Console.Write('X'); } // Erste Diagonale Zeichnen wo x ==y
                    else if (j == 11 - i && i != 0 && i != 11) { Console.Write('X'); } // Zweite Diagonale zeichnen. 
                    else if (i == 0 || i == 11 || j == 0 || j == 11) // Rechteck zeichnen
                    {
                        Console.Write('.');
                    }
                    else Console.Write(" ");
                }
                Console.WriteLine();

            }

        }
        //3.  Die eingebettete Pyramide
        //Ziel: Erstelle ein Rechteck (z. B. 15 Spalten, 8 Zeilen). Zeichne im unteren Bereich dieses Rechtecks eine zentrierte Pyramide
        //aus Doppelkreuzen (#), während der "Himmel" darüber mit Sternchen (*) gefüllt ist.
        //Hinweis: Die Breite der Pyramide muss pro Zeile nach unten hin symmetrisch zunehmen.

        static void Pyramide()
        {
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 15; j++)
                {
                    if (i == 7) { Console.Write("#"); } // Für Letzte Zeile weil da überall '#' geben soll
                    else if (j == 15 / 2 - i || j == 15 / 2 + i)  // 15/2 ist mittel Punkt. In jeder Zeile entfernt sich dieser Punkt 1 Einheit.
                    {
                        Console.Write("#");
                    }
                    else if (j < 15 / 2 - i || j > 15 / 2 + i) { Console.Write("*"); }
                    else Console.Write(" "); // wichtig wenn die Ziffer zwischen  j == 15/2-i und  j == 15 / 2 + i mach Leerzeichen

                }
                Console.WriteLine();
            }

        }
        //4.  Der umlaufende Rahmen (Das Schachbrett-Muster)
        //Ziel: Erstelle ein Rechteck (z. B. 10x10). Die äußeren Ränder bestehen komplett aus Rauten (#). Das Innere des Rechtecks soll
        //ein abwechselndes Schachbrettmuster aus Nullen (0) und Einsern (1) enthalten.Hinweis: Prüfe zuerst, ob du dich auf einem Rand
        //befindest (y == 0, x == 0, etc.). Wenn nicht, nutze den Modulo-Operator (%), um das Schachbrettmuster zu erzeugen.
        static bool isOne = true; // bekomme ich 1 oder 0
        static void Schachbrett()
        {
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    if (i == 0 || i == 9 || j == 0 || j == 9) // Rand zeichnen
                    {
                        Console.Write("#");
                    }
                    else // mit 0 und 1 ausfüllen
                    {
                        if (isOne)
                        {
                            Console.Write(1);
                        }
                        else { Console.Write(0); }
                        isOne = !isOne; // ändern um 1,0,1,0 in Folge zu haben
                    }

                }
                isOne = !isOne; //  Zeilenwechsel: Die nächste Zeile beginnt mit dem anderen Wert als die vorherige. Weil in Schach Weiß,Schwarz,Weiß ....
                Console.WriteLine();
            }

        }
        //5.  Der Zielscheiben-Kreis (Expertenmodus)
        //Ziel: Erstelle ein Quadrat (z. B. 15x15). Zeichne in die Mitte einen Kreis aus O-Zeichen (O).
        static void Aufgabe05()
        {
            for (int i = 0; i < 15; i++)
            {
                for (int j = 0; j < 15; j++) 
                {
                    if (i == 0 || i == 14 || j == 0 || j == 14) // Quadrat zeichnen
                    {
                        Console.Write('.');
                    }
                    // Linker und rechter Rand des Kreises zeichnen
                    else if (i >= 15 / 2 - 1 && i <= 15 / 2 + 1 && j == 15/2+3|| j == 15/2 -3 && i >= 15 / 2 - 1 && i <= 15 / 2 + 1) 
                    { Console.Write("O"); } 
                    //else if () { Console.Write("O"); }
                    else Console.Write(' ');
                }
                Console.WriteLine();
            }

        }
    }
}