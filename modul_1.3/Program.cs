using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите число: ");
        string? input = Console.ReadLine();

        if (string.IsNullOrEmpty(input))
        {
            Console.WriteLine("Ввод пуст. Введите число.");
            return;
        }

        // Проверяем, что введено именно число
        if (!long.TryParse(input, out _))
        {
            Console.WriteLine("Ошибка: введено не число.");
            return;
        }

        // Проверка на палиндром
        char[] arr = input.ToCharArray();
        Array.Reverse(arr);
        string reversed = new string(arr);

        if (input == reversed)
            Console.WriteLine("Число является палиндромом");
        else
            Console.WriteLine("Число не является палиндромом");
    }
}