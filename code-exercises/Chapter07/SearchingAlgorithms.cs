// Chapter 7 — Searching Algorithms

using System;
using System.Collections.Generic;

class SearchingAlgorithms
{
    // Linear Search — five variants
    static bool Contains(int[] arr, int t)       { foreach (int x in arr) if (x==t) return true; return false; }
    static int  IndexOf(int[] arr, int t)        { for (int i=0;i<arr.Length;i++) if (arr[i]==t) return i; return -1; }
    static int  LastIndexOf(int[] arr, int t)    { int last=-1; for (int i=0;i<arr.Length;i++) if (arr[i]==t) last=i; return last; }
    static int  CountOccurrences(int[] arr, int t){ int c=0; foreach (int x in arr) if (x==t) c++; return c; }
    static List<int> FindAll(int[] arr, int t)
    {
        var r = new List<int>();
        for (int i=0;i<arr.Length;i++) if (arr[i]==t) r.Add(i);
        return r;
    }

    // Binary Search — O(log n), requires sorted
    static int BinarySearch(int[] arr, int target)
    {
        int left = 0, right = arr.Length - 1;
        while (left <= right)
        {
            int mid = left + (right - left) / 2;
            if      (arr[mid] == target) return mid;
            else if (target < arr[mid])  right = mid - 1;
            else                         left  = mid + 1;
        }
        return -1;
    }

    // First occurrence in sorted array with duplicates
    static int FirstOccurrence(int[] arr, int t)
    {
        int left=0, right=arr.Length-1, result=-1;
        while (left<=right)
        {
            int mid = left+(right-left)/2;
            if (arr[mid]==t) { result=mid; right=mid-1; }
            else if (t<arr[mid]) right=mid-1; else left=mid+1;
        }
        return result;
    }

    // Last occurrence
    static int LastOccurrence(int[] arr, int t)
    {
        int left=0, right=arr.Length-1, result=-1;
        while (left<=right)
        {
            int mid = left+(right-left)/2;
            if (arr[mid]==t) { result=mid; left=mid+1; }
            else if (t<arr[mid]) right=mid-1; else left=mid+1;
        }
        return result;
    }

    // Rotated sorted array search — O(log n)
    static int SearchRotated(int[] arr, int target)
    {
        int left=0, right=arr.Length-1;
        while (left<=right)
        {
            int mid=left+(right-left)/2;
            if (arr[mid]==target) return mid;
            if (arr[left]<=arr[mid])
            {
                if (target>=arr[left] && target<arr[mid]) right=mid-1;
                else left=mid+1;
            }
            else
            {
                if (target>arr[mid] && target<=arr[right]) left=mid+1;
                else right=mid-1;
            }
        }
        return -1;
    }

    static void Main()
    {
        int[] data = { 5, 3, 8, 3, 9, 3, 1 };
        Console.WriteLine(IndexOf(data, 8));                           // 2
        Console.WriteLine(CountOccurrences(data, 3));                  // 3
        Console.WriteLine(string.Join(", ", FindAll(data, 3)));        // 1, 3, 5

        int[] sorted = { 2, 4, 7, 10, 15, 21, 30 };
        Console.WriteLine(BinarySearch(sorted, 15));                   // 4
        Console.WriteLine(BinarySearch(sorted, 13));                   // -1

        int[] dups = { 1, 2, 2, 2, 3, 4 };
        Console.WriteLine(FirstOccurrence(dups, 2));                   // 1
        Console.WriteLine(LastOccurrence(dups, 2));                    // 3

        int[] rotated = { 4, 5, 6, 7, 1, 2, 3 };
        Console.WriteLine(SearchRotated(rotated, 2));                  // 5
    }
}
