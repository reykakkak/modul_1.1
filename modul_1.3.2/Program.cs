using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите предельную сумму: ");
        int limit = int.Parse(Console.ReadLine()!);

        Random rand = new Random();
        int sum = 0;
        int count = 0;

        // Используем список для динамического добавления элементов
        var list = new System.Collections.Generic.List<int>();

        while (true)
        {
            int val = rand.Next(1, 10); // случайные числа 1–9

            if (sum + val > limit)
                break;

            list.Add(val);
            sum += val;
            count++;
        }

        Console.WriteLine("Массив:");
        foreach (var x in list) Console.Write(x + " ");
        Console.WriteLine($"\nСумма = {sum}, Количество элементов = {count}");
    }
}