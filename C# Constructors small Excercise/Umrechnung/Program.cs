namespace Umrechnung
{
    internal class Program
    {
        /*Schreiben Sie ein Programm „Umrechnung“, mit dem Sie eine beliebige Ganzzahl in
       eine Binärzahl, Oktanzahl oder Hexadezimalzahl umwandeln können. Bestimmen Sie
       die Umwandlungsart, indem Sie ein Auswahlmenü zur Verfügung stellen, in dem die
       oben genannten drei Optionen und die Auswahl „Ende des Programms“ wählbar sind.
       Beachten Sie, dass die Rechnung die umgekehrte Reihenfolge der Zahlen ergibt. Um die
       richtige Reihenfolge zu erreichen, müssen die Werte zunächst in einem Array
       abgespeichert werden und dann in umgekehrter Reihenfolge ausgegeben werden.
       Verwenden Sie ein Array der Größe 100. Beachten Sie, dass bei der Ausgabe von
       hexadezimalen Werten die Zahlen 10, 11, 12, 13, 14 und 15 durch die Buchstaben A, B,
       C, D, E und F dargestellt werden müssen.
       Nutzen sie optional ein Switch / Case
       1973 / 2 = 986 Rest 1
       986 / 2 = 493 Rest 0
       493 / 2 = 246 Rest 1
       246 / 2 = 123 Rest 0
       123 / 2 = 61 Rest 1
       61 / 2 = 30 Rest 1
       30 / 2 = 15 Rest 0
       15 / 2 = 7 Rest 1
       7 / 2 = 3 Rest 1
       3 / 2 = 1 Rest 1
       1 / 2 = 0 Rest 1
       Lösung: 11110110101*/
        static void Main(string[] args)
        {
            while (1 == 1)
            {
                Console.WriteLine("====Umrechnung====");
                Console.WriteLine("1. Ganzzahl in  Binärzahl");
                Console.WriteLine("2. Ganzzahl in  Oktanzahl");
                Console.WriteLine("3. Ganzzahl in  Hexadezimalzahl");
                Console.WriteLine("4. Programm beenden");

                Console.WriteLine("bitte wählen sie die Nummer der gewünschten Umrechnungsart aus\n");
                // wichtig KeyChar.ToString(); ist notwendig, um die Zahl der Taste zu lesen und den Unicode-Wert zu vermeiden
                int eingabe = Convert.ToInt32(Console.ReadKey().KeyChar.ToString()); // Eingabe als int speichern
                
                if (eingabe == 4) // beende die Methode wenn 4 ausgewählt wurde 
                {
                    Console.WriteLine("Program wird beendet");
                    return;
                }
                Console.WriteLine("\nWelche Zahl möchten Sie umwandeln");
                int zahl = Convert.ToInt32(Console.ReadLine()); // Zahl Speichern

                int[] inBinary = new int[100]; // Array mit 100 zeichen erstellen

                switch (eingabe)  // hängt von Auswahl des Menüs ab
                {
                    case 1: // in Binärzahl umwandeln

                        int index = 0; // Indicator für das Array
                        int arraysLänge = 0;
                        while (zahl != 0)
                        {
                            inBinary[index] = zahl % 2; // schreib 
                            zahl /= 2;
                            // erhöhe index und arraysLänge jedes Mal um 1
                            index++;
                            arraysLänge++;
                        }
                        int[] newinBinary = new int[arraysLänge]; // neues Array mit richtigen Länge schreiben
                        for (int i = 0; i < arraysLänge; i++)
                        {
                            newinBinary[i] = inBinary[i];
                        }

                        newinBinary = newinBinary.Reverse().ToArray(); // Array umdrehen
                        int counterLeerzeichen = 0; // nach 4 Ziffern füge Leerzeichen zu
                        foreach (int x in newinBinary) // schreib die Binärzahl 
                        {
                            Console.Write(x);
                            counterLeerzeichen++; // zähle Zifferzahl

                            // Leerzeichen nach jeweils 4 Zeichen einzufügen
                            //counterLeerzeichen != newinBinary.Length verhindert ein Leerzeichen am Ende
                            if (counterLeerzeichen % 4 == 0 && counterLeerzeichen != newinBinary.Length) { Console.Write(" "); }
                        }
                        Console.WriteLine("\n");
                        break;

                    case 2: // Oktanzahl
                            // Gundidee die Zahl in While Loop durch 8 teilen und jedes Mal die Zahl, die übrig bleibt, speichern
                        int index2 = 0; // Indicator für das Array
                        int arraysLänge2 = 0; // bestimmt die Länge des nächsten copy Arrays
                        while (zahl != 0)
                        {
                            // Elemente überschreiben aus dem Vorherigen leeren Index
                            inBinary[index2] = zahl % 8; // Umrechnung Ziffer für Ziffer um Oktanzahl zu bekommen. man speichert differenz von 8 hier
                            zahl /= 8;
                            // erhöhe index und arraysLänge jedes Mal um 1
                            index2++;
                            arraysLänge2++;
                        }
                        int[] newinBinary2 = new int[arraysLänge2]; // neues Array mit richtigen Länge schreiben
                        for (int i = 0; i < arraysLänge2; i++) // Die ersten Elemente des originalen Array übertragen
                        {
                            newinBinary2[i] = inBinary[i];
                        }
                        Array.Reverse(newinBinary2); // Array umdrehen
                        int counterLeerzeichen2 = 0; // nach 4 Ziffern füge Leerzeichen zu
                        foreach (int x in newinBinary2) // schreib die Binärzahl 
                        {
                            Console.Write(x);
                            counterLeerzeichen2++; // zähle Zifferzahl

                            // Leerzeichen nach jeweils 4 Zeichen einzufügen
                            //counterLeerzeichen != newinBinary.Length verhindert ein Leerzeichen am Ende
                            if (counterLeerzeichen2 % 3 == 0 && counterLeerzeichen2 != newinBinary2.Length) { Console.Write(" "); }
                        }
                        Console.WriteLine("\n");
                        break;
                    case 3:// Hexadezimalzahl Gleiche Prinzip aber mit einigen Anpassungen. Das Array wo ich die Werte gespeichert habe ist
                           // jetzt vom Typ char weil ich auch Buchstaben speichern muss
                        int index3 = 0;
                        int länge3 = 0;

                        while (zahl != 0)
                        {
                            inBinary[index3] = zahl % 16; // Speichere was übrig bleibt bei dem originalen Array. Und / 16 wegen Hexadezimalzahl
                            zahl = zahl / 16; // teile die Zahl durch 8

                            index3++;
                            länge3++;
                        }

                        char[] newinBinary3 = new char[länge3]; // Array von Type Char weil ich drin auch Buchstaben Speichern muss
                        for (int i = 0; i < länge3; i++) // Die ersten Elemente des originalen Array übertragen
                        {
                            // ersetzt die Zahlen von 10 bis 16 durch Buchstaben
                            switch (inBinary[i])
                            {
                                case 10:
                                    newinBinary3[i] = 'A';
                                    break;

                                case 11:
                                    newinBinary3[i] = 'B';
                                    break;

                                case 12:
                                    newinBinary3[i] = 'C';
                                    break;

                                case 13:
                                    newinBinary3[i] = 'D';
                                    break;

                                case 14:
                                    newinBinary3[i] = 'E';
                                    break;

                                case 15:
                                    newinBinary3[i] = 'F';
                                    break;

                                default:
                                    newinBinary3[i] = inBinary[i].ToString()[0]; // Muss den ersten Buchstaben des Strings speichern, wel newinBinary3[] Char array ist
                                    break;
                            }
                        }

                        Array.Reverse(newinBinary3); // Array umdrehen
                        int counterLeerzeichen3 = 0; // nach 4 Ziffern füge Leerzeichen zu
                        foreach (char x in newinBinary3) // schreib die Binärzahl 
                        {
                            Console.Write(x);
                            counterLeerzeichen3++; // zähle Zifferzahl

                            // Leerzeichen nach jeweils 4 Zeichen einzufügen
                            //counterLeerzeichen != newinBinary.Length verhindert ein Leerzeichen am Ende
                            if (counterLeerzeichen3 % 4 == 0 && counterLeerzeichen3 != newinBinary3.Length) { Console.Write(" "); }
                        }
                        Console.WriteLine("\n");
                        break;

                    default:
                        Console.WriteLine("Ungültige Eingabe. Versuche es Nochmal \n");
                        break;

                }







            }


        }
    }
}
