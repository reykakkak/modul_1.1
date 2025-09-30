using System;

class Program
{
    // Метод проверки числа на простоту
    static bool IsPrime(int number)
    {
        if (number < 2) return false;
        for (int i = 2; i <= Math.Sqrt(number); i++)
        {
            if (number % i == 0) return false;
        }
        return true;
    }

    static void Main()
    {
        Console.Write("Введите количество простых чисел (K): ");
        int K;
        while (!int.TryParse(Console.ReadLine(), out K) || K <= 0)
        {
            Console.Write("Введите положительное целое число: ");
        }

        int count = 0;     // Счётчик найденных простых чисел
        int number = 2;    // Начало поиска простых чисел

        while (count < K)
        {
            if (IsPrime(number))
            {
                Console.Write($"{number,5}"); // форматированный вывод
                count++;

                if (count % 10 == 0)  // переход на новую строку после каждых 10 чисел
                    Console.WriteLine();
            }
            number++;
        }
    }
}