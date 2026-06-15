// Chapter 6 — Sorting Algorithms

using System;

class SortingAlgorithms
{
    // Bubble Sort — O(n²), O(n) best with early-exit flag
    static void BubbleSort(int[] arr)
    {
        int n = arr.Length;
        for (int pass = 0; pass < n - 1; pass++)
        {
            bool swapped = false;
            for (int i = 0; i < n - 1 - pass; i++)
                if (arr[i] > arr[i + 1])
                {
                    (arr[i], arr[i + 1]) = (arr[i + 1], arr[i]);
                    swapped = true;
                }
            if (!swapped) break; // early exit
        }
    }

    // Selection Sort — always n-1 swaps, always O(n²)
    static void SelectionSort(int[] arr)
    {
        int n = arr.Length;
        for (int start = 0; start < n - 1; start++)
        {
            int minIdx = start;
            for (int i = start + 1; i < n; i++)
                if (arr[i] < arr[minIdx]) minIdx = i;
            if (minIdx != start)
                (arr[start], arr[minIdx]) = (arr[minIdx], arr[start]);
        }
    }

    // Insertion Sort — O(n) best on nearly-sorted
    static void InsertionSort(int[] arr)
    {
        for (int i = 1; i < arr.Length; i++)
        {
            int key = arr[i], j = i - 1;
            while (j >= 0 && arr[j] > key)
            {
                arr[j + 1] = arr[j];
                j--;
            }
            arr[j + 1] = key;
        }
    }

    // Sort strings — Insertion Sort with string.Compare
    static void InsertionSortStrings(string[] arr)
    {
        for (int i = 1; i < arr.Length; i++)
        {
            string key = arr[i]; int j = i - 1;
            while (j >= 0 && string.Compare(arr[j], key,
                   StringComparison.OrdinalIgnoreCase) > 0)
            {
                arr[j + 1] = arr[j]; j--;
            }
            arr[j + 1] = key;
        }
    }

    static void Print(int[] arr) => Console.WriteLine(string.Join(", ", arr));

    static void Main()
    {
        int[] a = { 5, 2, 8, 1, 4 };
        BubbleSort(a);    Print(a);  // 1, 2, 4, 5, 8

        int[] b = { 9, 4, 6, 2, 7 };
        SelectionSort(b); Print(b);  // 2, 4, 6, 7, 9

        int[] c = { 7, 3, 9, 1, 5 };
        InsertionSort(c); Print(c);  // 1, 3, 5, 7, 9

        string[] names = { "Sara", "Ali", "John", "Mina" };
        InsertionSortStrings(names);
        Console.WriteLine(string.Join(", ", names)); // Ali, John, Mina, Sara

        // Production: always use Array.Sort
        int[] d = { 5, 1, 9, 3, 7 };
        Array.Sort(d);
        Print(d); // 1, 3, 5, 7, 9
    }
}
