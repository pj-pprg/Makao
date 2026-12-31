using System;
using System.Collections.Generic;

namespace Karty
{
    public enum Kolor
    {
        Kier,
        Karo,
        Trefl,
        Pik
    }

    public enum Figura
    {
        Dwojka = 2,
        Trojka = 3,
        Czworka = 4,
        Piatka = 5,
        Szostka = 6,
        Siodemka = 7,
        Osemka = 8,
        Dziewiatka = 9,
        Dziesiatka = 10,
        Walet = 11,
        Dama = 12,
        Krol = 13,
        As = 14
    }

    public class Karta
    {
        public Kolor Kolor { get; }
        public Figura Figura { get; }

        public Karta(Kolor kolor, Figura figura)
        {
            Kolor = kolor;
            Figura = figura;
        }

        public override string ToString()
        {
            return $"{Figura} {Kolor}";
        }
    }

    public static class Talia
    {
        public static List<Karta> UtworzTalia()
        {
            var talia = new List<Karta>(52);

            foreach (Kolor kolor in Enum.GetValues(typeof(Kolor)))
            {
                foreach (Figura figura in Enum.GetValues(typeof(Figura)))
                {
                    talia.Add(new Karta(kolor, figura));
                }
            }

            return talia;
        }
        public static class RozdanieKart
        {
            public static List<Karta> RozdajKartyKomputer(List<Karta> talia, int liczbaKart)
            {
                var rozdaneKarty = new List<Karta>(liczbaKart);
                var random = new Random();

                for (int i = 0; i < 5; i++)
                {
                    int index = random.Next(talia.Count);
                    rozdaneKarty.Add(talia[index]);
                    talia.RemoveAt(index);
                }

                return rozdaneKarty;
            }
            public static List<Karta> RozdajKartyGracz(List<Karta> talia, int liczbaKart)
            {
                var rozdaneKarty = new List<Karta>(liczbaKart);
                var random = new Random();

                for (int i = 0; i < 5; i++)
                {
                    int index = random.Next(talia.Count);
                    rozdaneKarty.Add(talia[index]);
                    talia.RemoveAt(index);
                }

                return rozdaneKarty;
            }
        }
    }
}
