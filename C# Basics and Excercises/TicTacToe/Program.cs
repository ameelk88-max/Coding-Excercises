namespace TicTacToe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool spielAktiv = true;

            while (spielAktiv) 
            {
               int zugZähler = 0;
                string[] spielfeld = new string[9]; // Spielfeld besteht aus 9 Felder

                

            }
        }


        static void SpieldfeldZeichenn(string[] x) 
        {
            for (int i = 0; i < x.Length; i++)
            {
                x[i] = "-";
            }

            for (int i = 0; i < x.Length; i++) 
            {
                Console.Write(x[i]);

            
            }
        }
    }
}
