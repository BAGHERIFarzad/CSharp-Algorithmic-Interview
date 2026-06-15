// Chapter 1 — Exercise: Sum from 1 to n

using System;

class SumOneToN
{
    static long SumLoop(int n)
    {
        long sum = 0;
        for (int i = 1; i <= n; i++) sum += i;
        return sum;
    }

    // Gauss formula — O(1)
    static long SumGauss(int n) => (long)n * (n + 1) / 2;

    static void Main()
    {
        Console.WriteLine(SumLoop(100));    // 5050
        Console.WriteLine(SumGauss(100));   // 5050
    }
}
