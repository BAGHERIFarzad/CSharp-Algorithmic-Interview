// Chapter 4 — Strings & Text Algorithms

using System;
using System.Collections.Generic;
using System.Text;

class StringAlgorithms
{
    // Count vowels
    static int CountVowels(string text)
    {
        const string VOWELS = "aeiou";
        int count = 0;
        foreach (char c in text.ToLower())
            if (VOWELS.Contains(c)) count++;
        return count;
    }

    // Reverse string — two-pointer on char array
    static string Reverse(string text)
    {
        char[] chars = text.ToCharArray();
        int left = 0, right = chars.Length - 1;
        while (left < right)
        {
            (chars[left], chars[right]) = (chars[right], chars[left]);
            left++; right--;
        }
        return new string(chars);
    }

    // Palindrome — normalise + two-pointer, O(1) space
    static bool IsPalindrome(string text)
    {
        var sb = new StringBuilder();
        foreach (char c in text.ToLower())
            if (char.IsLetterOrDigit(c)) sb.Append(c);
        string clean = sb.ToString();
        int left = 0, right = clean.Length - 1;
        while (left < right)
            if (clean[left++] != clean[right--]) return false;
        return true;
    }

    // Anagram — frequency dictionary, O(n)
    static bool AreAnagrams(string a, string b)
    {
        a = a.ToLower().Replace(" ", "");
        b = b.ToLower().Replace(" ", "");
        if (a.Length != b.Length) return false;
        var freq = new Dictionary<char, int>();
        foreach (char c in a) freq[c] = freq.GetValueOrDefault(c, 0) + 1;
        foreach (char c in b)
        {
            if (!freq.ContainsKey(c) || freq[c] == 0) return false;
            freq[c]--;
        }
        return true;
    }

    // Word frequency
    static Dictionary<string, int> WordFrequency(string sentence)
    {
        var freq = new Dictionary<string, int>();
        foreach (string word in sentence.ToLower()
            .Split(new char[]{' ',',','.','!'}, StringSplitOptions.RemoveEmptyEntries))
            freq[word] = freq.GetValueOrDefault(word, 0) + 1;
        return freq;
    }

    static void Main()
    {
        Console.WriteLine(CountVowels("algorithm"));         // 3
        Console.WriteLine(Reverse("dotnet"));                // tentod
        Console.WriteLine(IsPalindrome("A man a plan a canal Panama")); // True
        Console.WriteLine(AreAnagrams("listen", "silent")); // True

        var freq = WordFrequency("to be or not to be");
        foreach (var p in freq) Console.WriteLine($"{p.Key}: {p.Value}");
    }
}
