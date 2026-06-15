// Chapter 10 — 2D Arrays & Matrix Algorithms

using System;
using System.Collections.Generic;

class MatrixAlgorithms
{
    static void Print(int[,] m)
    {
        for (int r=0;r<m.GetLength(0);r++)
        {
            for (int c=0;c<m.GetLength(1);c++) Console.Write($"{m[r,c],4}");
            Console.WriteLine();
        }
    }

    // Sum all elements
    static int MatrixSum(int[,] m)
    {
        int sum=0;
        for (int r=0;r<m.GetLength(0);r++)
            for (int c=0;c<m.GetLength(1);c++) sum+=m[r,c];
        return sum;
    }

    // Row and column sums — single pass
    static void RowAndColSums(int[,] m)
    {
        int rows=m.GetLength(0), cols=m.GetLength(1);
        int[] rowSums=new int[rows], colSums=new int[cols];
        int diagSum=0;
        for (int r=0;r<rows;r++)
            for (int c=0;c<cols;c++)
            {
                rowSums[r]+=m[r,c]; colSums[c]+=m[r,c];
                if (r==c) diagSum+=m[r,c];
            }
        for (int r=0;r<rows;r++) Console.WriteLine($"Row {r}: {rowSums[r]}");
        for (int c=0;c<cols;c++) Console.WriteLine($"Col {c}: {colSums[c]}");
        Console.WriteLine($"Main diagonal: {diagSum}");
    }

    // Find max with position
    static (int val, int r, int c) FindMax(int[,] m)
    {
        int max=m[0,0], maxR=0, maxC=0;
        for (int r=0;r<m.GetLength(0);r++)
            for (int c=0;c<m.GetLength(1);c++)
                if (m[r,c]>max) { max=m[r,c]; maxR=r; maxC=c; }
        return (max, maxR, maxC);
    }

    // Transpose in-place (square matrix)
    static void Transpose(int[,] m)
    {
        int n=m.GetLength(0);
        for (int r=0;r<n;r++)
            for (int c=r+1;c<n;c++)
                (m[r,c], m[c,r]) = (m[c,r], m[r,c]);
    }

    // Search all positions of a value
    static List<(int r, int c)> Search(int[,] m, int target)
    {
        var pos = new List<(int,int)>();
        for (int r=0;r<m.GetLength(0);r++)
            for (int c=0;c<m.GetLength(1);c++)
                if (m[r,c]==target) pos.Add((r,c));
        return pos;
    }

    static void Main()
    {
        int[,] matrix = { {1,2,3},{4,5,6},{7,8,9} };
        Console.WriteLine($"Sum: {MatrixSum(matrix)}"); // 45
        RowAndColSums(matrix);

        var (val,r,c) = FindMax(matrix);
        Console.WriteLine($"Max={val} at [{r},{c}]");  // 9 at [2,2]

        Transpose(matrix);
        Console.WriteLine("After transpose:"); Print(matrix);
        // 1 4 7 / 2 5 8 / 3 6 9
    }
}
