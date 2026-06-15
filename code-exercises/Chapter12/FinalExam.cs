// Chapter 12 — Final Mixed Practice Exam
// All 8 exercises + Mini Challenge

using System;
using System.Collections.Generic;
using System.Linq;

class FinalExam
{
    // Exercise 1: Sum of even numbers
    static int SumEven(int n)
    {
        int sum=0; for (int i=2;i<=n;i+=2) sum+=i; return sum;
    }
    static int SumEvenFormula(int n) { int k=n/2; return k*(k+1); } // O(1)

    // Exercise 2: Count vowels
    static int CountVowels(string text)
    {
        const string V="aeiou"; int c=0;
        foreach (char ch in text.ToLower()) if (V.Contains(ch)) c++;
        return c;
    }

    // Exercise 3: Find max without LINQ
    static (int max, int idx) FindMax(int[] arr)
    {
        int max=arr[0], idx=0;
        for (int i=1;i<arr.Length;i++) if (arr[i]>max) { max=arr[i]; idx=i; }
        return (max, idx);
    }

    // Exercise 4: Remove duplicates preserving order
    static List<int> RemoveDuplicates(List<int> numbers)
    {
        var seen=new HashSet<int>(); var result=new List<int>();
        foreach (int n in numbers) if (seen.Add(n)) result.Add(n);
        return result;
    }

    // Exercise 5: Word frequency
    static Dictionary<string,int> WordFrequency(string sentence)
    {
        var freq=new Dictionary<string,int>();
        foreach (string w in sentence.ToLower()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries))
            freq[w]=freq.GetValueOrDefault(w,0)+1;
        return freq;
    }

    // Exercise 6: Binary search
    static int BinarySearch(int[] arr, int target)
    {
        int left=0, right=arr.Length-1;
        while (left<=right)
        {
            int mid=left+(right-left)/2;
            if (arr[mid]==target) return mid;
            if (target<arr[mid]) right=mid-1; else left=mid+1;
        }
        return -1;
    }

    // Exercise 7: Matrix row/col sums + diagonal — single pass
    static void MatrixSums(int[,] m)
    {
        int rows=m.GetLength(0), cols=m.GetLength(1);
        int[] rowSums=new int[rows], colSums=new int[cols]; int diag=0;
        for (int r=0;r<rows;r++) for (int c=0;c<cols;c++)
        {
            rowSums[r]+=m[r,c]; colSums[c]+=m[r,c];
            if (r==c) diag+=m[r,c];
        }
        for (int r=0;r<rows;r++) Console.WriteLine($"Row {r}: {rowSums[r]}");
        for (int c=0;c<cols;c++) Console.WriteLine($"Col {c}: {colSums[c]}");
        Console.WriteLine($"Diagonal: {diag}");
    }

    // Exercise 8: Recursive power
    static long Power(int b, int e) { if(e==0) return 1; return b*Power(b,e-1); }
    static long PowerIter(int b, int e) { long r=1; for(int i=0;i<e;i++) r*=b; return r; }

    // Mini Challenge: Most frequent word (first on tie)
    static string MostFrequentWord(string sentence)
    {
        string[] words=sentence.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var freq=new Dictionary<string,int>();
        string best=""; int bestCount=0;
        foreach (string w in words)
        {
            freq[w]=freq.GetValueOrDefault(w,0)+1;
            if (freq[w]>bestCount) { bestCount=freq[w]; best=w; } // strict > = first on tie
        }
        return $"\"{best}\" ({bestCount}x)";
    }

    static void Main()
    {
        Console.WriteLine("=== Exercise 1: Sum Even ===");
        Console.WriteLine(SumEven(10));          // 30
        Console.WriteLine(SumEvenFormula(10));   // 30

        Console.WriteLine("=== Exercise 2: Count Vowels ===");
        Console.WriteLine(CountVowels("Hello World")); // 3

        Console.WriteLine("=== Exercise 3: Find Max ===");
        var (max, idx) = FindMax(new[]{12,5,90,31,7});
        Console.WriteLine($"Max={max} at index {idx}"); // 90 at index 2

        Console.WriteLine("=== Exercise 4: Remove Duplicates ===");
        var unique = RemoveDuplicates(new List<int>{4,2,4,7,2,9,7});
        Console.WriteLine(string.Join(", ", unique)); // 4, 2, 7, 9

        Console.WriteLine("=== Exercise 5: Word Frequency ===");
        foreach (var p in WordFrequency("to be or not to be"))
            Console.WriteLine($"{p.Key}: {p.Value}");

        Console.WriteLine("=== Exercise 6: Binary Search ===");
        Console.WriteLine(BinarySearch(new[]{2,5,8,12,16,23,38}, 16)); // 4
        Console.WriteLine(BinarySearch(new[]{2,5,8,12,16,23,38}, 10)); // -1

        Console.WriteLine("=== Exercise 7: Matrix Sums ===");
        MatrixSums(new int[,]{{1,2,3},{4,5,6},{7,8,9}});

        Console.WriteLine("=== Exercise 8: Recursive Power ===");
        Console.WriteLine(Power(2, 5));     // 32
        Console.WriteLine(PowerIter(2, 5)); // 32

        Console.WriteLine("=== Mini Challenge: Most Frequent Word ===");
        Console.WriteLine(MostFrequentWord("to be or not to be")); // "to" (2x)
    }
}
