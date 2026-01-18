using System;
using System.Collections.Generic;

namespace ProjektCRUD
{
    class Produkt
    {
        public int Id;
        public string Nazwa;
        public string Kategoria;
        public double Cena;
    }

    class Program
    {
        static List<Produkt> produkty = new List<Produkt>();
        static int nextId = 1;

        static void Main()
        {
            while (true)
            {
                Console.WriteLine("\n1. Dodaj produkt");
                Console.WriteLine("2. Wyświetl produkty");
                Console.WriteLine("3. Edytuj produkt");
                Console.WriteLine("4. Usuń produkt");
                Console.WriteLine("0. Wyjście");
                Console.Write("Wybór: ");

                string wybor = Console.ReadLine();

                if (wybor == "0") break;

                switch (wybor)
                {
                    case "1":
                        Dodaj();
                        break;
                    case "2":
                        Wyswietl();
                        break;
                    case "3":
                        Edytuj();
                        break;
                    case "4":
                        Usun();
                        break;
                }
            }
        }

        static void Dodaj()
        {
            Produkt p = new Produkt();
            p.Id = nextId++;

            Console.Write("Nazwa: ");
            p.Nazwa = Console.ReadLine();

            Console.Write("Kategoria (odzież/obuwie): ");
            p.Kategoria = Console.ReadLine();

            Console.Write("Cena: ");
            p.Cena = double.Parse(Console.ReadLine());

            produkty.Add(p);
            Console.WriteLine("Dodano produkt.");
        }

        static void Wyswietl()
        {
            if (produkty.Count == 0)
            {
                Console.WriteLine("Brak produktów.");
                return;
            }

            foreach (var p in produkty)
            {
                Console.WriteLine($"{p.Id} | {p.Nazwa} | {p.Kategoria} | {p.Cena} zł");
            }
        }

        static void Edytuj()
        {
            Console.Write("ID produktu: ");
            int id = int.Parse(Console.ReadLine());

            foreach (var p in produkty)
            {
                if (p.Id == id)
                {
                    Console.Write("Nowa nazwa: ");
                    p.Nazwa = Console.ReadLine();

                    Console.Write("Nowa kategoria: ");
                    p.Kategoria = Console.ReadLine();

                    Console.Write("Nowa cena: ");
                    p.Cena = double.Parse(Console.ReadLine());

                    Console.WriteLine("Produkt zaktualizowany.");
                    return;
                }
            }

            Console.WriteLine("Nie znaleziono produktu.");
        }

        static void Usun()
        {
            Console.Write("ID produktu: ");
            int id = int.Parse(Console.ReadLine());

            for (int i = 0; i < produkty.Count; i++)
            {
                if (produkty[i].Id == id)
                {
                    produkty.RemoveAt(i);
                    Console.WriteLine("Produkt usunięty.");
                    return;
                }
            }

            Console.WriteLine("Nie znaleziono produktu.");
        }
    }
}
