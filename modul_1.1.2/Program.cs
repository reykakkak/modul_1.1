using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите целое число: ");
        int num = Convert.ToInt32(Console.ReadLine());

        if (num % 2 == 0)
            Console.WriteLine($"{num} — чётное число");
        else
            Console.WriteLine($"{num} — нечётное число");
    }
}