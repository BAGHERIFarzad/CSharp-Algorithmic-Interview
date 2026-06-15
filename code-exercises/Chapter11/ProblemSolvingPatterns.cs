// Chapter 11 — Problem-Solving Patterns

using System;
using System.Collections.Generic;
using System.Linq;

class ProblemSolvingPatterns
{
    // ─── Two Pointers ────────────────────────────────────────────────────────
    static (int,int)? PairSum(int[] sorted, int target)
    {
        int left=0, right=sorted.Length-1;
        while (left<right)
        {
            int s=sorted[left]+sorted[right];
            if      (s==target) return (sorted[left], sorted[right]);
            else if (s<target)  left++;
            else                right--;
        }
        return null;
    }

    static bool IsPalindrome(string word)
    {
        word = word.ToLower();
        int left=0, right=word.Length-1;
        while (left<right) if (word[left++]!=word[right--]) return false;
        return true;
    }

    // ─── Fixed Sliding Window ─────────────────────────────────────────────────
    static int MaxWindowSum(int[] arr, int k)
    {
        int sum=0;
        for (int i=0;i<k;i++) sum+=arr[i];
        int max=sum;
        for (int i=k;i<arr.Length;i++)
        {
            sum+=arr[i]; sum-=arr[i-k];
            max=Math.Max(max,sum);
        }
        return max;
    }

    // ─── Variable Sliding Window ──────────────────────────────────────────────
    static int LongestUniqueSubstring(string s)
    {
        var last=new Dictionary<char,int>();
        int maxLen=0, left=0;
        for (int right=0;right<s.Length;right++)
        {
            char c=s[right];
            if (last.ContainsKey(c) && last[c]>=left) left=last[c]+1;
            last[c]=right;
            maxLen=Math.Max(maxLen,right-left+1);
        }
        return maxLen;
    }

    // ─── Prefix Sum ───────────────────────────────────────────────────────────
    static int[] BuildPrefix(int[] arr)
    {
        int[] p=new int[arr.Length+1];
        for (int i=0;i<arr.Length;i++) p[i+1]=p[i]+arr[i];
        return p;
    }
    static int RangeSum(int[] prefix, int left, int right)
        => prefix[right+1]-prefix[left];

    // ─── Kadane's Algorithm ───────────────────────────────────────────────────
    static (int sum, int start, int end) Kadane(int[] arr)
    {
        int cur=arr[0], best=arr[0], curStart=0, bestStart=0, bestEnd=0;
        for (int i=1;i<arr.Length;i++)
        {
            if (arr[i]>cur+arr[i]) { cur=arr[i]; curStart=i; }
            else cur+=arr[i];
            if (cur>best) { best=cur; bestStart=curStart; bestEnd=i; }
        }
        return (best, bestStart, bestEnd);
    }

    // ─── Min/Max with tie-breaking ────────────────────────────────────────────
    static int ClosestToZero(int[] temps)
    {
        int closest=temps[0];
        foreach (int t in temps)
        {
            int dT=Math.Abs(t), dB=Math.Abs(closest);
            if (dT<dB || (dT==dB && t>closest)) closest=t;
        }
        return closest;
    }

    static void Main()
    {
        Console.WriteLine(PairSum(new[]{1,3,5,7,9,11}, 12));   // (1, 11)
        Console.WriteLine(IsPalindrome("racecar"));             // True
        Console.WriteLine(MaxWindowSum(new[]{2,1,5,1,3,2},3)); // 9
        Console.WriteLine(LongestUniqueSubstring("abcabcbb")); // 3

        int[] arr={3,1,4,1,5,9,2,6};
        int[] pref=BuildPrefix(arr);
        Console.WriteLine(RangeSum(pref,2,5));                  // 19

        var (sum,start,end) = Kadane(new[]{-2,1,-3,4,-1,2,1,-5,4});
        Console.WriteLine($"Max subarray sum={sum} [{start},{end}]"); // 6 [3,6]

        Console.WriteLine(ClosestToZero(new[]{-5,3,-3,8,-1})); // -1
    }
}
