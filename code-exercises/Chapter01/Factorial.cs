// Chapter 1 — Foundations of Algorithmic Thinking
// Exercise: Factorial — iterative and recursive

using System;

class Factorial
{
    // Iterative — O(n) time, O(1) space
    static long FactorialIterative(int n)
    {
        if (n < 0) throw new ArgumentException("n must be >= 0");
        long result = 1;
        for (int i = 2; i <= n; i++)
            result *= i;
        return result;
    }

    // Recursive — O(n) time, O(n) space
    static long FactorialRecursive(int n)
    {
        if (n <= 1) return 1;
        return n * FactorialRecursive(n - 1);
    }

    static void Main()
    {
        Console.WriteLine(FactorialIterative(5));   // 120
        Console.WriteLine(FactorialRecursive(5));   // 120
        Console.WriteLine(FactorialIterative(0));   // 1
        Console.WriteLine(FactorialIterative(10));  // 3628800
    }
}
