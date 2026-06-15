// Chapter 8 — Recursion

using System;
using System.Collections.Generic;

class RecursionExercises
{
    // Factorial — recursive and iterative
    static long FactorialRec(int n)   { if (n<=1) return 1; return n*FactorialRec(n-1); }
    static long FactorialIter(int n)  { long r=1; for(int i=2;i<=n;i++) r*=i; return r; }

    // Fibonacci — recursive (with memoization) and iterative
    static Dictionary<int,long> memo = new Dictionary<int,long>();
    static long FibMemo(int n)
    {
        if (n<=1) return n;
        if (memo.ContainsKey(n)) return memo[n];
        memo[n] = FibMemo(n-1) + FibMemo(n-2);
        return memo[n];
    }

    // Sum of digits — recursive
    static int SumDigitsRec(int n)
    {
        n = Math.Abs(n);
        if (n < 10) return n;
        return n % 10 + SumDigitsRec(n / 10);
    }

    // Binary search — recursive
    static int BinarySearchRec(int[] arr, int target, int left, int right)
    {
        if (left > right) return -1;
        int mid = left + (right-left)/2;
        if (arr[mid]==target) return mid;
        if (target<arr[mid]) return BinarySearchRec(arr, target, left, mid-1);
        return BinarySearchRec(arr, target, mid+1, right);
    }

    // Power — recursive, iterative, fast (O log n)
    static long PowerRec(int b, int e)  { if(e==0) return 1; return b*PowerRec(b,e-1); }
    static long PowerIter(int b, int e) { long r=1; for(int i=0;i<e;i++) r*=b; return r; }
    static long PowerFast(long b, int e)
    {
        if(e==0) return 1;
        if(e%2==0) { long h=PowerFast(b,e/2); return h*h; }
        return b*PowerFast(b,e-1);
    }

    // Countdown — simple recursion example
    static void CountDown(int n)
    {
        if (n<=0) { Console.WriteLine("Go!"); return; }
        Console.Write(n + " ");
        CountDown(n-1);
    }

    static void Main()
    {
        Console.WriteLine(FactorialRec(5));          // 120
        Console.WriteLine(FibMemo(10));              // 55
        Console.WriteLine(SumDigitsRec(472));        // 13

        int[] sorted = { 2,4,7,10,15,21,30 };
        Console.WriteLine(BinarySearchRec(sorted, 15, 0, sorted.Length-1)); // 4

        Console.WriteLine(PowerFast(2, 10));         // 1024
        CountDown(5);                                // 5 4 3 2 1 Go!
    }
}
