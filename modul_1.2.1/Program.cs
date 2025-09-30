using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите размер массива N: ");
        int n = int.Parse(Console.ReadLine()!);

        double[] arr = new double[n];

        Console.WriteLine("Введите элементы массива:");
        for (int i = 0; i < n; i++)
            arr[i] = double.Parse(Console.ReadLine()!);

        double maxAbs = 0;
        foreach (var val in arr)
            if (Math.Abs(val) > maxAbs) maxAbs = Math.Abs(val);

        for (int i = 0; i < n; i++)
            arr[i] /= maxAbs;

        Console.WriteLine("Нормированный массив:");
        foreach (var val in arr)
            Console.Write(val + " ");
    }
}