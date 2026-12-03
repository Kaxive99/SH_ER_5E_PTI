using System;

namespace NotatkiKonsola
{
    /********************************************************
    * nazwa klasy: Notatka
    * opis: Klasa modeluje pojedynczą notatkę tekstową, przechowując 
    *       jej identyfikator, tytuł oraz treść, a także zliczając 
    *       wszystkie utworzone instancje za pomocą pola statycznego.
    * pola: licznik - pole statyczne zliczające utworzone notatki (private)
    *       id - unikalny numeryczny identyfikator notatki (private)
    *       tytul - tytuł notatki (protected)
    *       tresc - treść notatki (protected)
    * metody: Wyswietl - bezparametrowa metoda wyświetlająca tytuł i treść
    *         Diagnostyka - bezparametrowa metoda wypisująca wszystkie pola oddzielone średnikami
    * autor: Eric Sharma VE
    ********************************************************/
    public class Notatka
    {

        private static int licznik = 0;

        private int id;

        protected string tytul;
        protected string tresc;

        public static int Licznik => licznik;


        public Notatka(string tytul, string tresc)
        {

            licznik++;
            this.id = licznik;
            this.tytul = tytul;
            this.tresc = tresc;
        }

        public void Wyswietl()
        {
            Console.WriteLine("========================================");
            Console.WriteLine($"Tytuł: {tytul}");
            Console.WriteLine($"Treść: {tresc}");
            Console.WriteLine("========================================");
        }

        public void Diagnostyka()
        {
            Console.WriteLine($"{licznik};{id};{tytul};{tresc}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== TEST KLASY NOTATKA (INF.04) ===\n");

            Notatka notatka1 = new Notatka(
                "Lista zadań",
                "Przygotować projekt konsolowy i zrobić zrzut ekranu."
            );

            Notatka notatka2 = new Notatka(
                "Ważne terminy",
                "Oddanie projektu: do 18.09.2026."
            );

            Console.WriteLine("--- METODA WYŚWIETLAJĄCA ---");
            notatka1.Wyswietl();
            Console.WriteLine();
            notatka2.Wyswietl();

            Console.WriteLine("\n--- METODA DIAGNOSTYCZNA (licznik;id;tytul;tresc) ---");
            notatka1.Diagnostyka();
            notatka2.Diagnostyka();

            Console.WriteLine($"\nŁączna liczba utworzonych notatek: {Notatka.Licznik}");

            Console.WriteLine("\nNaciśnij dowolny klawisz, aby zakończyć...");
            Console.ReadKey();
        }
    }
}