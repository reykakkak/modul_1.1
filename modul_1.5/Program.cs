using System;

class Program
{
    static void Main()
    {
        Random rand = new Random();
        int number = rand.Next(1, 11);

        Console.Write("Угадайте число от 1 до 10: ");
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int guess))
        {
            Console.WriteLine("Ошибка: нужно ввести число!");
            return;
        }

        if (guess == number)
            Console.WriteLine("Поздравляю! Вы угадали число!");
        else
            Console.WriteLine($"Не угадали. Загаданное число: {number}");
    }
}
