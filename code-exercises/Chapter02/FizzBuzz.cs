// Chapter 2 — Exercise: FizzBuzz (two approaches)

using System;

class FizzBuzz
{
    // Classic — combined condition FIRST
    static void Classic(int n)
    {
        for (int i = 1; i <= n; i++)
        {
            if      (i % 3 == 0 && i % 5 == 0) Console.WriteLine("FizzBuzz");
            else if (i % 3 == 0)               Console.WriteLine("Fizz");
            else if (i % 5 == 0)               Console.WriteLine("Buzz");
            else                               Console.WriteLine(i);
        }
    }

    // String-building — no order dependency (scales to more rules)
    static void Clean(int n)
    {
        for (int i = 1; i <= n; i++)
        {
            string output = "";
            if (i % 3 == 0) output += "Fizz";
            if (i % 5 == 0) output += "Buzz";
            Console.WriteLine(output.Length > 0 ? output : i.ToString());
        }
    }

    static void Main() => Classic(20);
}
