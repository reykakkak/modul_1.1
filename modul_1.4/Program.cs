using System;

class Program
{
    static void Main()
    {
        string[] cities = { "Москва", "Лондон", "Париж", "Берлин", "Рим" };

        Console.Write("Введите название города: ");
        string? input = Console.ReadLine();

        if (string.IsNullOrEmpty(input))
        {
            Console.WriteLine("Ввод пуст. Попробуйте снова.");
            return;
        }

        int index = Array.IndexOf(cities, input);

        if (index != -1)
            Console.WriteLine($"Город найден. Индекс: {index}");
        else
            Console.WriteLine("Такого города нет в массиве.");
    }
}
