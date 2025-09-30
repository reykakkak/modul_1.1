using System;

class Program
{
    static void Main()
    {
        Random rand = new Random();
        int[] arr = new int[10];

        for (int i = 0; i < arr.Length; i++)
            arr[i] = rand.Next(1, 101); // случайные числа 1–100

        Console.WriteLine("Исходный массив:");
        foreach (var val in arr) Console.Write(val + " ");
        Console.WriteLine();

        Console.Write("Введите число для замены максимального: ");
        int x = int.Parse(Console.ReadLine()!);

        int maxIndex = 0;
        for (int i = 1; i < arr.Length; i++)
            if (arr[i] > arr[maxIndex]) maxIndex = i;

        arr[maxIndex] = x;

        Console.WriteLine("Изменённый массив:");
        foreach (var val in arr) Console.Write(val + " ");
    }
}