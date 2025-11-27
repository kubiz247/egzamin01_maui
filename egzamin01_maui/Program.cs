using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace egzamin01_maui
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ile kostek chcesz rzucic? (3-10)\n");
            int kostki = int.Parse(Console.ReadLine());

            /*
                nazwa:      <RzucKostkami>
                opis:       <Funkcja symulujaca rzucanie kostkami>
                parametry:  <int liczbaKostek - liczba kostek do rzucenia>
                zwracany typ i opis: <void - brak>
                autor: Jakub S.
             */
            void RzucKostkami(int liczbaKostek)
            {
                Random rand = new Random();
                int suma = 0;
                for (int i = 0; i < liczbaKostek; i++)
                {
                    int rzut = rand.Next(0, 6);
                    Console.WriteLine($"Kostka {i + 1}: {rzut}");
                    suma += rzut;
                }
                Console.WriteLine($"Suma punktow: {suma}");

                Console.WriteLine("\nCzy chcesz rzucic ponownie? (t/n)");
                string odpowiedz = Console.ReadLine();
                if(odpowiedz.ToLower() == "t")
                {
                    RzucKostkami(liczbaKostek);
                }
                else
                {
                    Console.WriteLine("Koniec gry.");
                }
            }

            RzucKostkami(kostki);
        }
    }
}
