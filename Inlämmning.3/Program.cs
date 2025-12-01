using System;
using System.ComponentModel.Design;
namespace inlämmning3
{
    class Program
    {
        static void Main(string[] args)
        {
            int röd = 1;
            int blå = 2;
            int grön = 3;
            int gul = 4;
            int orange = 5;
            int lila = 6;
            int rosa = 7;
            int cyan = 8;
            int vit = 9;
            int svart = 10;

            Random slump = new Random();

            Console.WriteLine("Hur många färger vill du välja?");
            int antal = int.Parse(Console.ReadLine());

            for (int i = 0; i < antal; i++)
            {
                int färg = slump.Next(11);

                if (färg == röd)
                {
                    Console.WriteLine("Röd");
                }
                else if (färg == blå)
                {
                    Console.WriteLine("Blå");
                }
                else if (färg == gul)
                {
                    Console.WriteLine("Gul");
                }
                else if (färg == orange)
                {
                    Console.WriteLine("Orange");
                }
                else if (färg == lila)
                {
                    Console.WriteLine("Lila");
                }
                else if (färg == rosa)
                    {
                    Console.WriteLine("Rosa");
                }
                else if (färg == cyan)
                {
                    Console.WriteLine("Cyan");
                }
                else if (färg == vit)
                {
                    Console.WriteLine("Vit");
                }
                else if (färg == svart)
                {
                    Console.WriteLine("Svart");
                }
            }



        }
    }
}