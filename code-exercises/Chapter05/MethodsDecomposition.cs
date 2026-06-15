// Chapter 5 — Methods, Functions & Problem Decomposition

using System;
using System.Collections.Generic;

class MethodsDecomposition
{
    // IsPrime — Checker pattern
    static bool IsPrime(int n)
    {
        if (n < 2)      return false;
        if (n == 2)     return true;
        if (n % 2 == 0) return false;
        for (int i = 3; i * i <= n; i += 2)
            if (n % i == 0) return false;
        return true;
    }

    // SumDigits — digit extraction pattern
    static int SumDigits(int n)
    {
        n = Math.Abs(n);
        int sum = 0;
        while (n > 0) { sum += n % 10; n /= 10; }
        return sum;
    }

    // DigitalRoot — reuses SumDigits (decomposition compounding)
    static int DigitalRoot(int n)
    {
        n = Math.Abs(n);
        while (n >= 10) n = SumDigits(n);
        return n;
    }

    // Fibonacci — iterative generator
    static List<long> GenerateFibonacci(int count)
    {
        var result = new List<long>();
        if (count <= 0) return result;
        result.Add(0); if (count == 1) return result;
        result.Add(1); if (count == 2) return result;
        for (int i = 2; i < count; i++)
            result.Add(result[i-1] + result[i-2]);
        return result;
    }

    // Recursion preview — factorial
    static long Factorial(int n)
    {
        if (n <= 1) return 1;
        return n * Factorial(n - 1);
    }

    static void Main()
    {
        Console.WriteLine(IsPrime(17));         // True
        Console.WriteLine(SumDigits(472));      // 13
        Console.WriteLine(DigitalRoot(493));    // 7
        Console.WriteLine(string.Join(", ", GenerateFibonacci(10)));
        // 0, 1, 1, 2, 3, 5, 8, 13, 21, 34
        Console.WriteLine(Factorial(5));        // 120
    }
}
