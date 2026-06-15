// Chapter 2 — Exercise: Prime Number Check — O(sqrt(n))

using System;

class PrimeCheck
{
    static bool IsPrime(int n)
    {
        if (n < 2)          return false;
        if (n == 2)         return true;
        if (n % 2 == 0)     return false;
        for (int i = 3; i * i <= n; i += 2)
            if (n % i == 0) return false;
        return true;
    }

    static void PrintPrimes(int n)
    {
        for (int i = 2; i <= n; i++)
            if (IsPrime(i)) Console.Write(i + " ");
        Console.WriteLine();
    }

    static void Main()
    {
        Console.WriteLine(IsPrime(17));   // True
        Console.WriteLine(IsPrime(100));  // False
        PrintPrimes(50);                  // 2 3 5 7 11 13 17 19 23 29 31 37 41 43 47
    }
}
