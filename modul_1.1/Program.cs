using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите температуру: ");
        double temp = Convert.ToDouble(Console.ReadLine());

        Console.Write("Введите единицу измерения (C/F): ");
        char unit = Char.ToUpper(Console.ReadKey().KeyChar);
        Console.WriteLine();

        if (unit == 'C')
        {
            double fahrenheit = (temp * 9 / 5) + 32;
            Console.WriteLine($"{temp}°C = {fahrenheit}°F");
        }
        else if (unit == 'F')
        {
            double celsius = (temp - 32) * 5 / 9;
            Console.WriteLine($"{temp}°F = {celsius}°C");
        }
        else
        {
            Console.WriteLine("Ошибка: неизвестная единица измерения.");
        }
    }
}