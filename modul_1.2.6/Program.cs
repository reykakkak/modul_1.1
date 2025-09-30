using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Размер массива всегда = 10");
        int n = 10;
        Random rand = new Random();

        double[] arr = new double[n];
        for (int i = 0; i < n; i++)
            arr[i] = rand.NextDouble() * 20 - 10; // [-10,10)

        Console.WriteLine("Исходный массив:");
        for (int i = 0; i < n; i++)
            Console.WriteLine($"{i}: {arr[i]:F2}");

        int[] indices = new int[n];
        for (int i = 0; i < n; i++)
            indices[i] = i;

        Array.Sort(indices, (i, j) => arr[i].CompareTo(arr[j]));

        Console.WriteLine("Массив индексов (по возрастанию значений):");
        foreach (int index in indices)
            Console.Write(index + " ");
    }
}