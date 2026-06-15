// Chapter 9 — Dictionaries, HashSet & Frequency Counting

using System;
using System.Collections.Generic;

class DictionaryHashSet
{
    // Detect duplicates — HashSet O(n)
    static bool ContainsDuplicate(int[] arr)
    {
        var seen = new HashSet<int>();
        foreach (int x in arr) if (!seen.Add(x)) return true;
        return false;
    }

    // First duplicate
    static int? FirstDuplicate(int[] arr)
    {
        var seen = new HashSet<int>();
        foreach (int x in arr) if (!seen.Add(x)) return x;
        return null;
    }

    // Word frequency
    static Dictionary<string,int> WordFrequency(string sentence)
    {
        var freq = new Dictionary<string,int>();
        foreach (string w in sentence.ToLower()
            .Split(new char[]{' ',',','.','!','?'}, StringSplitOptions.RemoveEmptyEntries))
            freq[w] = freq.GetValueOrDefault(w, 0) + 1;
        return freq;
    }

    // Most frequent element
    static int FindMostFrequent(int[] arr)
    {
        var freq = new Dictionary<int,int>();
        foreach (int x in arr) freq[x] = freq.GetValueOrDefault(x,0)+1;
        int best=arr[0], max=0;
        foreach (var p in freq) if (p.Value>max) { max=p.Value; best=p.Key; }
        return best;
    }

    // First non-repeating character — two passes
    static char? FirstNonRepeating(string text)
    {
        var freq = new Dictionary<char,int>();
        foreach (char c in text) freq[c] = freq.GetValueOrDefault(c,0)+1;
        foreach (char c in text) if (freq[c]==1) return c;
        return null;
    }

    // Two Sum — O(n) with Dictionary
    static (int,int)? TwoSum(int[] arr, int target)
    {
        var seen = new Dictionary<int,int>();
        for (int i=0;i<arr.Length;i++)
        {
            int comp = target - arr[i];
            if (seen.ContainsKey(comp)) return (seen[comp], i);
            seen[arr[i]] = i;
        }
        return null;
    }

    // Group Anagrams
    static List<List<string>> GroupAnagrams(string[] words)
    {
        var groups = new Dictionary<string,List<string>>();
        foreach (string word in words)
        {
            char[] c = word.ToLower().ToCharArray(); Array.Sort(c);
            string key = new string(c);
            if (!groups.ContainsKey(key)) groups[key] = new List<string>();
            groups[key].Add(word);
        }
        return new List<List<string>>(groups.Values);
    }

    static void Main()
    {
        Console.WriteLine(ContainsDuplicate(new[]{4,7,2,7,9})); // True
        Console.WriteLine(FirstDuplicate(new[]{4,7,2,7,9}));    // 7
        Console.WriteLine(FindMostFrequent(new[]{5,1,5,2,5,2,1})); // 5
        Console.WriteLine(FirstNonRepeating("swiss"));            // w

        var result = TwoSum(new[]{2,7,11,15}, 9);
        Console.WriteLine(result); // (0, 1)

        foreach (var g in GroupAnagrams(new[]{"eat","tea","tan","ate","nat","bat"}))
            Console.WriteLine("[" + string.Join(", ", g) + "]");
    }
}
