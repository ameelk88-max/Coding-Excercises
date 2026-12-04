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
          
        
        
        }
    }


}

