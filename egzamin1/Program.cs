using System;
namespace Sortowanie
{
    class Program
    {
        static void Main(string[] args)
        {
            const int liczbaksiazek = 5;
            int[] ksiazki = new int[liczbaksiazek];
            Console.WriteLine("podaj numery 5 ksiazek do posortowania: ");
            for (int i = 0; i < liczbaksiazek; i++)
            {
                Console.WriteLine($"podaj numer ksiazki nr{i + 1}: ");
                string input = Console.ReadLine();
                if(int.TryParse(input,out int numer))
                {
                    if(numer >=1 && numer <=10)
                    {
                        ksiazki[i] = numer;
                    }
                    else
                    {
                        Console.WriteLine("liczba jest poza przedzialem ");
                        return;
                    }
                }
                else
                {
                    Console.WriteLine("nieprawidlowy format liczby");
                    return;
                 }
            }
            SortowanieB(ksiazki);
            Console.WriteLine("\nlista ksiazek: ");
            foreach (int k in ksiazki)
            {
                Console.WriteLine($"- {k}");
            }
        }
        static void SortowanieB(int[] tablica)
        {
            int n = tablica.Length;
            for (int i = 0;i < n - 1;i++)
            {
                for(int j =0;j<n-i-1;j++)
                {
                    if (tablica[j]>tablica[j + 1])
                    {
                        int temp = tablica[j];
                        tablica[j] = tablica[j + 1];
                        tablica[j + 1] = temp;
                    }
                }
            }
        }
    }
}
/****************************************************

 * klasa: Program

 * co klasa reprezentuje:

 *   Klasa realizuje aplikację konsolową, która umożliwia

 *   wprowadzenie 5 numerów książek i ich posortowanie

 *   w kolejności rosnącej (od najmniejszego do największego)

 *   z wykorzystaniem algorytmu sortowania bąbelkowego.

 *

 * pola klasy:
*   brak (wszystkie zmienne są lokalne w metodach)
 * metody klasy:

 *   - Main() — metoda główna programu, pobiera dane od użytkownika,

 *               sprawdza poprawność wprowadzonych liczb i wypisuje wynik.

 *   - SortowanieBabelkowe() — metoda pomocnicza sortująca liczby

 *               w tablicy za pomocą sortowania bąbelkowego.

 *

 * autor: fabian

 ****************************************************/
