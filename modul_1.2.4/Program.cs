using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите размер массива K: ");
        int k = int.Parse(Console.ReadLine()!);

        Random rand = new Random();
        int[] arr = new int[k];

        for (int i = 0; i < k; i++)
            arr[i] = rand.Next(-100, 101); // диапазон [-100,100]

        Console.WriteLine("Массив:");
        foreach (int val in arr) Console.Write(val + " ");
        Console.WriteLine();

        int minIndex = 0, maxIndex = 0;
        for (int i = 1; i < k; i++)
        {
            if (arr[i] < arr[minIndex]) minIndex = i;
            if (arr[i] > arr[maxIndex]) maxIndex = i;
        }

        int start = Math.Min(minIndex, maxIndex);
        int end = Math.Max(minIndex, maxIndex);

        Console.WriteLine("Элементы между min и max (включая их):");
        for (int i = start; i <= end; i++)
            Console.Write(arr[i] + " ");
    }
}