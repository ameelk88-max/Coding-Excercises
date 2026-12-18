using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Runtime.ConstrainedExecution;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace ConsolemusterAufgaben
{
    internal class Consolemuster_2
    {
        //Vorbereitung:
        //Erstellen Sie einen Algorithmus der nacheinander das kleine 1x1 ausgibt, also 1ner reihe is 10, 2er reihe bis 20 usw.
        //1 2 3 4 5 6 7 8 9 10
        //2 4 6 8 10 12 14 16 18 20
        //3 6 9 12 15 18 21 24 27 30
        //4 8 12 16 20 24 28 32 36 40
        //5 10 15 20 25 30 35 40 45 50
        //6 12 18 24 30 36 42 48 54 60
        //7 14 21 28 35 42 49 56 63 70
        //8 16 24 32 40 48 56 64 72 80
        //9 18 27 36 45 54 63 72 81 90
        //10 20 30 40 50 60 70 80 90 100
        public static void Muster0()
        {
            int zahl = 1;
            for (int i = 0; i < 10; i++)
            {
                for (int j = 1; j < 10; j++)
                {
                    Console.Write(j * zahl + " ");
                }
                zahl++;
                Console.WriteLine();
            }
        }

        // Aufgabe: Level 1
        //Erzeugen Sie eine Ausgabe auf der Console mit Hilfe von Fallunterscheidungen und Schleifen.
        //Hinweis: Console.ForegroundColor = ConsoleColor.White;(C#)
        //Uses crt; TextColor(red); (PASCAL)

        public static void Muster01a() //Zeichne  X 9 Zeilen 15 Spalten mit unterschiedlichen Farben 
        {
            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 15; j++)
                {
                    if (i >= 0 && i <= 2) { Console.ForegroundColor = ConsoleColor.Gray; }
                    else if (i >= 3 && i <= 5) { Console.ForegroundColor = ConsoleColor.Red; }
                    else if (i >= 6 && i <= 8) { Console.ForegroundColor = ConsoleColor.Yellow; }
                    Console.Write("X");

                }
                Console.WriteLine();
            }
        }
        // Aufgabe: Level 1
        // Erzeugen Sie eine Ausgabe auf der Console mit Hilfe von Fallunterscheidungen und Schleifen.
        // Hinweis: Console.ForegroundColor = ConsoleColor.White;
        //Uses crt; TextColor(red); (PASCAL)
        //*****XXXXX
        //***** OOOOO
        //*****XXXXX
        //* ****OOOOO
        //* ****XXXXX
        //OOOOOOOOOO
        //XXXXXXXXXX
        //OOOOOOOOOO
        //XXXXXXXXXX
        //OOOOOOOOOO
        public static void Muster01b()
        {
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    if (i >= 0 && i <= 4 && j <= 4)
                    {
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.Write('*');
                    }
                    else if (i % 2 == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write('X');
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write('O');
                    }
                }
                Console.WriteLine();
            }
        }
        // Aufgabe: Level 2
        // Erzeugen Sie eine Ausgabe auf der Console mit Hilfe von Fallunterscheidungen und Schleifen.
        // Hinweis: Console.ForegroundColor = ConsoleColor.White;
        //Uses crt; TextColor(red); (PASCAL)

        public static void Muster02a()
        {
            Console.WriteLine(" _  _  _  _  _  _  ");
            int mitteX = 9 / 2; // die mittlere Zeile
            for (int x = 0; x < 9; x++) // für jede Zeile
            {
                // Entfernung von der mittleren Zeile berechnen
                int abstand = Math.Abs(mitteX - x); // Math Abs gibt immer posive Zahlen, dadurch habe ich jetzt immer den Abstand
                for (int y = 0; y < 6; y++) // für jede Spalte
                {
                    if (y > abstand && abstand == 4) // bei ersten und letzten Spalten muss letzter Feld leer sein
                    {
                        Console.BackgroundColor = ConsoleColor.Black;
                        Console.Write("|_|");
                    }
                    else if (y + 1 > abstand) // jede höher die entfernung zur mitteleren Zeile, desto wenige rote Felder gibt es
                    {
                        Console.BackgroundColor = ConsoleColor.Red;
                        Console.Write("|_|");
                    }
                    else if (x == mitteX) // Färbe die mittlere Zeile mit Rot
                    {
                        Console.BackgroundColor = ConsoleColor.Red;
                        Console.Write("|_|");
                    }
                    else
                    {
                        Console.BackgroundColor = ConsoleColor.Black;
                        Console.Write("|_|");
                    }
                }
                Console.BackgroundColor = ConsoleColor.Black;
                Console.WriteLine();
            }


        }

        public static void Muster02b()
        {
            int ausgangSpalte = 4;
            // Ich brauche die Grenzen, um zu wissen. ab x = was macht man die farbe also x < untereGrenze oder x > obereGrenze
            int untereGrenze;
            int obereGrenze;
            Console.WriteLine(" _  _  _  _  _  _  ");
            for (int i = 0; i < 9; i++)
            {

                for (int j = 0; j < 6; j++)
                {
                    int abstand = Math.Abs(ausgangSpalte - j); // Abstand zum Ausgangspunkt berechnen.
                    Console.Write(abstand);
                    untereGrenze = abstand * 2;
                    obereGrenze = 9 - abstand * 2; // Die Anzahl der Zeilen ist 9 
                    if (j == 0 || j == 1)  // die ersten zwei Spalten sind ohne Farbe
                    {
                        Console.BackgroundColor = ConsoleColor.Black;
                        Console.Write("|_|");
                    }
                    else if (j == ausgangSpalte) // vierte Spalte ist Gefärbt
                    {
                        Console.BackgroundColor = ConsoleColor.Blue;
                        Console.Write("|_|");
                    }
                    else if (i >= untereGrenze && i < obereGrenze) // je mehr man sich von der Spalte 4 (ausgangSpalte), desto weniger (-2) Farben bekommt er je Spalte
                    {
                        Console.BackgroundColor = ConsoleColor.Blue;
                        Console.Write("|_|");
                    }

                    else Console.Write("|_|"); // 
                    Console.BackgroundColor = ConsoleColor.Black; // Farbe zurücksetzen am Ende
                }
                Console.BackgroundColor = ConsoleColor.Black; // Farbe zurücksetzen
                Console.WriteLine();
            }
        }

        public static void Muster3a()
        {
            Console.WriteLine(" _  _  _  _  _  _  ");
            for (int i = 0; i < 10; i++)
            {
                //int rozZähler = i - j * 2;
                for (int j = 0; j < 6; j++)
                {

                    if (i >= j && i < 5 && j < 4)  // erste Hälfte des blauen Dreiecks
                    {
                        Console.BackgroundColor = ConsoleColor.Blue;
                        Console.Write("|_|");
                    }
                    else if (j >= i && i <= 4)
                    {
                        Console.BackgroundColor = ConsoleColor.White; // das weiße obere Teil
                        Console.Write("|_|");
                    }
                    else if (j >= 9 - i)
                    {
                        Console.BackgroundColor = ConsoleColor.Red; // das  rote untere Teil
                        Console.Write("|_|");
                    }
                    else
                    {
                        Console.BackgroundColor = ConsoleColor.Blue; // Zweite Hälfte des Dreiecks
                        Console.Write("|_|");
                    }

                    Console.BackgroundColor = ConsoleColor.Black;
                }
                Console.WriteLine();
            }
        }
        public static void Muster3b() // C Zeichnen
        {
            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 6; j++)
                {
                    if (j == 0 || i == 0 || i == 8) // Rände Zeichnen
                    {
                        Console.BackgroundColor = ConsoleColor.Red;
                        Console.Write("   ");
                    }
                    else if ((i <= 2 || i >= 6) && j <= 2)  // 2,3 Spalte Zeichnen
                    {
                        Console.BackgroundColor = ConsoleColor.Red;
                        Console.Write("   ");
                    }
                    else // der Rest ist weiß
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.Write("   ");
                    }
                }
                Console.WriteLine();
                Console.BackgroundColor = ConsoleColor.Black;
            }
        }

        public static void Muster4() //Großbritanien Flagge
        { 
        int zahlX = 0; // X Achse Zahlen kennzeichnen
        int zahlY = 0; // Y Achse Zahlen kennzeichnen

            Console.Write("  .");
            for (int x = 0; x < 15; x++)  // y Koordinaten zeichnen
            {

                Console.Write( " " + zahlY +" ");
                zahlY++;
            }
            Console.WriteLine("                  ");
            Console.WriteLine();
            for (int x = 0; x < 14; x++)
            {
               
                Console.Write($"{zahlX,2} ");
                zahlX++;
                for (int y = 0; y < 15; y++)
                {
                    if ((y == x+1&& y!=6 && y!=8) || (y== 13-x && y!=0 && y!=8&& y!= 6) ) // Von Oben Links nach Unten Rechts rote Diagonale zeichnen
                    {
                        Console.BackgroundColor = ConsoleColor.Red;
                        Console.Write("|_|");
                    }
                    else if ((x> y && x<5) || (y <= 11-x && x>7&&x<12)) // Die Linken baluen Formen gezeichnet
                    {
                        Console.BackgroundColor = ConsoleColor.Blue;
                        Console.Write("|_|");
                    }
                   
                    else if ((y> x+2 && y<6) || (14-y> x+2 && 14 - y < 6)  ) // Bedingung + seine Spiegelung
                    {
                        Console.BackgroundColor = ConsoleColor.Blue;
                        Console.Write("|_|");
                    }
                    /*else if ((13 -y> x+2 && 13-y<6)) // gespiegelte Bedingung 
                    {
                        Console.BackgroundColor = ConsoleColor.Blue;
                        Console.Write("|_|");
                    }*/
                    else if (x==6 || y== 7) // Zeichne die roten mittleren Hauptlinien
                    {
                        Console.BackgroundColor = ConsoleColor.Red;
                        Console.Write("|_|");
                    }
                    else 
                    {
                        Console.BackgroundColor = ConsoleColor.Black;
                        Console.Write("|_|");
                    }
                }
                Console.BackgroundColor = ConsoleColor.Black;
                Console.WriteLine();        
            }
        }
    }
}

