<div align="center">
  <img src="assets/cover.png" alt="C# Algorithmic Interview: Cracking the Code" width="320"/>

  # C# Algorithmic Interview: Cracking the Code
  ### First Edition — 2026

  **Author: Farzad Bagheri**

  [![C#](https://img.shields.io/badge/Language-C%23-239120?style=flat&logo=csharp)](https://learn.microsoft.com/en-us/dotnet/csharp/)
  [![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat&logo=dotnet)](https://dotnet.microsoft.com/)
  [![Level](https://img.shields.io/badge/Level-Beginner%20to%20Intermediate-00C6A7?style=flat)]()
  [![Chapters](https://img.shields.io/badge/Chapters-12-FF6B35?style=flat)]()
  [![License](https://img.shields.io/badge/License-MIT-yellow?style=flat)](LICENSE)

</div>

---

## 📖 About This Book

A complete beginner-to-intermediate C# algorithmic preparation path — from your very first loop to FAANG-ready interview patterns. Every chapter includes theory, step-by-step trace tables, fully annotated code, common mistakes, and mock interview questions.

---

## 📚 Chapters

| # | Chapter | Topics | Read Online |
|---|---------|--------|-------------|
| 00 | Pre-Chapter — Front Matter | About, Preface, How to Use This Book | [Open](chapters/Chapter00_PreChapter.html) |
| 01 | Foundations of Algorithmic Thinking | Variables, loops, 7-step method, C# basics | [Open](chapters/Chapter01_Foundations.html) |
| 02 | Conditions, Loops & Classic Patterns | if/else, for/while, FizzBuzz, Prime Check | [Open](chapters/Chapter02_Conditions_Loops.html) |
| 03 | Arrays, Lists & Collection Algorithms | int[], List\<T\>, 6 patterns, Reverse in-place | [Open](chapters/Chapter03_Arrays_Lists.html) |
| 04 | Strings & Text Algorithms | char, string methods, Palindrome, Anagram | [Open](chapters/Chapter04_Strings.html) |
| 05 | Methods, Functions & Problem Decomposition | SRP, 6 patterns, Fibonacci, Recursion preview | [Open](chapters/Chapter05_Methods_Decomposition.html) |
| 06 | Sorting Algorithms | Bubble, Selection, Insertion, O(n²) vs O(n log n) | [Open](chapters/Chapter06_Sorting.html) |
| 07 | Searching Algorithms | Linear Search, Binary Search, Rotated Array | [Open](chapters/Chapter07_Searching.html) |
| 08 | Recursion | Base case, stack, memoization, Tree traversal | [Open](chapters/Chapter08_Recursion.html) |
| 09 | Dictionaries, HashSet & Frequency Counting | Dictionary\<K,V\>, HashSet, Two Sum, Group Anagrams | [Open](chapters/Chapter09_Dictionaries_HashSet.html) |
| 10 | 2D Arrays & Matrix Algorithms | Nested loops, diagonals, transpose, search | [Open](chapters/Chapter10_Matrices.html) |
| 11 | Problem-Solving Patterns | 13 patterns, Sliding Window, Prefix Sum, Kadane's | [Open](chapters/Chapter11_Problem_Solving_Patterns.html) |
| 12 | Final Mixed Practice Exam | 8 Exercises + 15-Question Grand Mock Interview | [Open](chapters/Chapter12_Final_Exam.html) |

---

## 💻 Code Exercises

All C# source files are in the [`code-exercises/`](code-exercises/) folder, organised by chapter:

```
code-exercises/
├── Chapter01/   Factorial.cs · SumOneToN.cs
├── Chapter02/   FizzBuzz.cs · PrimeCheck.cs
├── Chapter03/   ArrayAlgorithms.cs
├── Chapter04/   StringAlgorithms.cs
├── Chapter05/   MethodsDecomposition.cs
├── Chapter06/   SortingAlgorithms.cs
├── Chapter07/   SearchingAlgorithms.cs
├── Chapter08/   Recursion.cs
├── Chapter09/   DictionaryHashSet.cs
├── Chapter10/   MatrixAlgorithms.cs
├── Chapter11/   ProblemSolvingPatterns.cs
└── Chapter12/   FinalExam.cs
```

### How to run any exercise

```bash
# Option 1: .NET CLI
dotnet script code-exercises/Chapter06/SortingAlgorithms.cs

# Option 2: Create a console project
dotnet new console -n AlgoExercises
cp code-exercises/Chapter06/SortingAlgorithms.cs AlgoExercises/Program.cs
cd AlgoExercises && dotnet run

# Option 3: Online compilers
# → https://dotnetfiddle.net
# → https://www.onlinegdb.com/online_csharp_compiler
```

---

## 🗺️ Pattern Quick Reference

| Pattern | Trigger phrase | Key tool |
|---------|---------------|----------|
| Counter | "how many", "count" | `if(cond) count++` |
| Min/Max tracking | "closest", "best", "minimum" | init to `arr[0]` |
| Frequency counting | "how often", "most common" | `Dictionary<T,int>` |
| Uniqueness / dedup | "already seen", "first duplicate" | `HashSet<T>` |
| Two pointers | "palindrome", "pair sum" | `left=0, right=n-1` |
| Fixed sliding window | "every k elements" | add right, remove left |
| Variable sliding window | "longest substring" | left + right + Dict |
| Prefix sum | "sum from i to j" | `prefix[j+1]-prefix[i]` |
| Kadane's algorithm | "maximum subarray" | `cur = max(arr[i], cur+arr[i])` |
| Binary search | "sorted array", "find index" | `left + (right-left)/2` |
| Simulation | "each turn", "game loop" | state variables + loop |

---

## 📋 Requirements

- **.NET 8.0** or higher
- Any C# IDE: **Visual Studio**, **VS Code** (with C# extension), or **JetBrains Rider**
- Or use an online compiler — no installation needed

---

## 📄 License

This project is licensed under the **MIT License** — see [LICENSE](LICENSE) for details.

---

<div align="center">
  <sub>C# Algorithmic Interview: Cracking the Code — First Edition 2026 — Farzad Bagheri</sub>
</div>
