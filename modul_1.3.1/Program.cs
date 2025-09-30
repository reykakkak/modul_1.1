using System;

class Program
{
    // Статический метод для вычисления НОД (алгоритм Евклида)
    static int GCD(int a, int b)
    {
        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }

    static void Main()
    {
        Console.Write("Введите числитель (неотрицательный): ");
        int numerator = int.Parse(Console.ReadLine()!);

        Console.Write("Введите знаменатель (положительный): ");
        int denominator = int.Parse(Console.ReadLine()!);

        if (denominator <= 0)
        {
            Console.WriteLine("Знаменатель должен быть положительным!");
            return;
        }

        int gcd = GCD(numerator, denominator);

        numerator /= gcd;
        denominator /= gcd;

        Console.WriteLine($"Сокращённая дробь: {numerator}/{denominator}");
    }
}