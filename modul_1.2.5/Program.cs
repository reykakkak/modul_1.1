using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.Write("Введите K: ");
        int k = int.Parse(Console.ReadLine()!);

        Random rand = new Random();
        char[] arr = new char[k];

        string alphabet = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
        string vowels = "аеёиоуыэюя";

        for (int i = 0; i < k; i++)
            arr[i] = alphabet[rand.Next(alphabet.Length)];

        Console.WriteLine("Исходный массив:");
        foreach (char c in arr) Console.Write(c + " ");
        Console.WriteLine();

        string consonantsStr = "";
        foreach (char c in arr)
            if (!vowels.Contains(c)) consonantsStr += c;

        char[] consonants = consonantsStr.ToCharArray();

        Console.WriteLine("Массив согласных:");
        foreach (char c in consonants) Console.Write(c + " ");
    }
}