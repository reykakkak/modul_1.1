using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите размер квадратной матрицы N: ");
        int n = int.Parse(Console.ReadLine()!);

        Random rand = new Random();
        int[,] matrix = new int[n, n];

        // Заполняем матрицу случайными числами [-50,50]
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                matrix[i, j] = rand.Next(-50, 51);

        Console.WriteLine("Исходная матрица:");
        PrintMatrix(matrix);

        // Считаем суммы строк и сортируем по ним
        int[][] rows = new int[n][];
        int[] sums = new int[n];

        for (int i = 0; i < n; i++)
        {
            rows[i] = new int[n];
            int rowSum = 0;
            for (int j = 0; j < n; j++)
            {
                rows[i][j] = matrix[i, j];
                rowSum += matrix[i, j];
            }
            sums[i] = rowSum;
        }

        Array.Sort(sums, rows); // сортировка строк по суммам

        Console.WriteLine("Матрица после сортировки строк по возрастанию суммы:");
        foreach (var row in rows)
        {
            foreach (var val in row)
                Console.Write(val.ToString().PadLeft(5));
            Console.WriteLine();
        }
    }

    static void PrintMatrix(int[,] matrix)
    {
        int n = matrix.GetLength(0);
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
                Console.Write(matrix[i, j].ToString().PadLeft(5));
            Console.WriteLine();
        }
    }
}