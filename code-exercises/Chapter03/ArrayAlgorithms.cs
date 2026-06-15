// Chapter 3 — Arrays, Lists & Collection Algorithms

using System;
using System.Collections.Generic;

class ArrayAlgorithms
{
    // Six patterns in a single pass
    static void SixPatterns(int[] data)
    {
        int sum = 0, min = data[0], max = data[0], count = 0;
        bool found = false;
        const int target = 10;

        foreach (int x in data)
        {
            sum += x;
            if (x < min) min = x;
            if (x > max) max = x;
            if (x % 2 == 0) count++;
            if (x == target) found = true;
        }

        double avg = (double)sum / data.Length;
        Console.WriteLine($"Sum={sum}  Avg={avg:F2}  Min={min}  Max={max}  Evens={count}  Found10={found}");
    }

    // Second largest — O(n), no sort
    static int SecondLargest(int[] arr)
    {
        int max = int.MinValue, second = int.MinValue;
        foreach (int x in arr)
        {
            if (x > max)                    { second = max; max = x; }
            else if (x > second && x != max)  second = x;
        }
        return second;
    }

    // Reverse in-place — two pointers
    static void ReverseInPlace(int[] arr)
    {
        int left = 0, right = arr.Length - 1;
        while (left < right)
        {
            (arr[left], arr[right]) = (arr[right], arr[left]);
            left++; right--;
        }
    }

    // Partition into evens and odds
    static (List<int> evens, List<int> odds) Partition(int[] numbers)
    {
        var evens = new List<int>();
        var odds  = new List<int>();
        foreach (int n in numbers)
            if (n % 2 == 0) evens.Add(n);
            else            odds.Add(n);
        return (evens, odds);
    }

    static void Main()
    {
        int[] data = { 8, 3, 15, 2, 10, 7 };
        SixPatterns(data);

        Console.WriteLine(SecondLargest(new[] { 3, 1, 4, 1, 5, 9, 2, 6 })); // 6

        int[] arr = { 1, 2, 3, 4, 5 };
        ReverseInPlace(arr);
        Console.WriteLine(string.Join(", ", arr)); // 5, 4, 3, 2, 1

        var (evens, odds) = Partition(new[] { 4, 7, 10, 13, 18 });
        Console.WriteLine("Evens: " + string.Join(", ", evens));
        Console.WriteLine("Odds:  " + string.Join(", ", odds));
    }
}
