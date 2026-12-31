using System;
using System.Collections.Generic;
using Karty;

namespace Makao
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Rozdanie kart dla komputera:");
            for (int i = 0; i < 5; i++)
            {
                var karta = Talia.RozdanieKart.RozdajKartyKomputer(Talia.UtworzTalia(), 5);
                Console.Write(i + 1 + ". ");
                Console.WriteLine(karta[i]);
            }
            Console.WriteLine();

            Console.WriteLine("Rozdanie kart dla gracza:");
            for (int i = 0; i < 5; i++)
            {
                var karta = Talia.RozdanieKart.RozdajKartyGracz(Talia.UtworzTalia(), 5);
                Console.Write(i + 1 + ". ");
                Console.WriteLine(karta[i]);
            }
            Console.WriteLine();

            Console.WriteLine("Stos kart:");
            for (int i = 0; i < Talia.UtworzTalia().Count; i++)
            {
                Console.Write(i + 1 + ". ");
                Console.WriteLine(Talia.UtworzTalia()[i]);
            }
        }
    }
}