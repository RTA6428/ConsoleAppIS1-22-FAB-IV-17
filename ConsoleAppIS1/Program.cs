using System;
using System.Linq;
using System.Text;

class Program
{
    static void Main()
    {
        //Исходные параметры 
        int LEN = 22;
        int K = 7;
        int SEED = 1724;
        string PREFIX = "HELLO_2";

        Console.OutputEncoding = Encoding.UTF8;
        
        //Сообщения
        Console.WriteLine("=== ЧАСТЬ 1: Сообщения ===");

        string P1 = BuildP1(PREFIX, LEN);
        string P2 = BuildP2(LEN);

        byte[] p1 = Encoding.ASCII.GetBytes(P1);
        byte[] p2 = Encoding.ASCII.GetBytes(P2);

        Console.WriteLine("P1: " + P1);
        Console.WriteLine("P2: " + P2);
        Console.WriteLine($"Длина P1 = {p1.Length}, P2 = {p2.Length}");

        //Шифрование
        Console.WriteLine("\n=== ЧАСТЬ 2: Шифрование ===");

        byte[] G = GenerateGamma(LEN, SEED);

        byte[] C1 = XOR(p1, G);
        byte[] C2 = XOR(p2, G);

        PrintHex("P1", p1);
        PrintHex("P2", p2);
        PrintHex("G ", G);
        PrintHex("C1", C1);
        PrintHex("C2", C2);

        //Атака
        Console.WriteLine("\n=== ЧАСТЬ 3: Атака ===");

        byte[] X = XOR(C1, C2);

        byte[] prefixBytes = Encoding.ASCII.GetBytes(PREFIX);
        byte[] recovered = new byte[K];

        for (int i = 0; i < K; i++)
        {
            recovered[i] = (byte)(X[i] ^ prefixBytes[i]);
        }

        string recoveredText = Encoding.ASCII.GetString(recovered);
        string realPrefix = P2.Substring(0, K);

        Console.WriteLine("Восстановленный префикс P2: " + recoveredText);
        Console.WriteLine("Реальный префикс P2:        " + realPrefix);
        Console.WriteLine("Совпадение: " + (recoveredText == realPrefix ? "ДА" : "НЕТ"));

        //Исправление
        Console.WriteLine("\n=== ЧАСТЬ 4: Исправление ===");

        byte[] G2 = GenerateGamma(LEN, SEED + 1);
        byte[] C2_fixed = XOR(p2, G2);

        byte[] X2 = XOR(C1, C2_fixed);

        byte[] recovered2 = new byte[K];
        for (int i = 0; i < K; i++)
        {
            recovered2[i] = (byte)(X2[i] ^ prefixBytes[i]);
        }

        string recoveredText2 = Encoding.ASCII.GetString(recovered2);

        Console.WriteLine("После исправления:");
        Console.WriteLine("Восстановлено: " + recoveredText2);
        Console.WriteLine("Совпадение: " + (recoveredText2 == realPrefix ? "ДА" : "НЕТ"));
    }

    //Генерация P1
    static string BuildP1(string prefix, int len)
    {
        string baseText = prefix + " THIS IS MESSAGE 1 DEMO";
        return baseText.Substring(0, len);
    }

    //Генерация P2
    static string BuildP2(int len)
    {
        string text = "SECRETS ARE HIDDEN HERE!!";
        return text.Substring(0, len);
    }

    //Гамма
    static byte[] GenerateGamma(int len, int seed)
    {
        Random rnd = new Random(seed);
        byte[] g = new byte[len];
        rnd.NextBytes(g);
        return g;
    }

    //XOR
    static byte[] XOR(byte[] a, byte[] b)
    {
        return a.Zip(b, (x, y) => (byte)(x ^ y)).ToArray();
    }

    //HEX вывод (первые 16 байт)
    static void PrintHex(string label, byte[] data)
    {
        Console.Write(label + ": ");
        for (int i = 0; i < Math.Min(16, data.Length); i++)
        {
            Console.Write(data[i].ToString("X2") + " ");
        }
        Console.WriteLine();
    }
}