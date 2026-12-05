using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;

namespace AdventOfCode.Aoc2026.Day3;

public class Day3 : Problem
{
   private const char Tree = '#';


   public override void Run()
   {
      string[] lines = ReadInputFile();

      Console.WriteLine("Part 1:");
      Console.WriteLine(CountSquares(lines));

      Console.WriteLine("Part 2:");
      Console.WriteLine(CountSquaresIncludingRotated(lines));
   }

   public static int CountSquares(string[] lines)
   {
      var squareCount = 0;

      for (int i = 0; i < lines.Length - 1; i++)
      {
         for (int j = 0; j < lines[0].Length - 1; j++)
         {
            squareCount += GetSquareSizesForOrigin(i, j, lines).Count();
         }
      }

      return squareCount;
   }

   public static int CountSquaresIncludingRotated(string[] lines)
   {
      var squareCount = 0;

      for (int i = 0; i < lines.Length - 1; i++)
      {
         for (int j = 0; j < lines[0].Length - 1; j++)
         {
            squareCount += GetSquareSizesForOrigin(i, j, lines).Count();
            squareCount += GetCountOfRotatedSquaresForOrigin(i, j, lines);
         }
      }

      return squareCount;
   }

   // Origin means upper left corner
   private static IEnumerable<int> GetSquareSizesForOrigin(int row, int col, string[] lines)
   {
      for (int size = 1; row + size < lines.Length && col + size < lines[0].Length; size++)
      {
         if (IsSquare(row, col, size, lines))
         {
            yield return size;
         }
      }
   }

   private static bool IsSquare(int i, int j, int size, string[] lines)
   {
      if (lines[i][j] != Tree)
      {
         return false;
      }

      if (lines[i + size][j] != Tree)
      {
         return false;
      }

      if (lines[i][j + size] != Tree)
      {
         return false;
      }

      if (lines[i + size][j + size] != Tree)
      {
         return false;
      }

      return true;
   }

   // Origin for a rotate square means top-most point
   private static int GetCountOfRotatedSquaresForOrigin(int row, int col, string[] lines)
   {
      if (lines[row][col] != Tree)
      {
         return 0;
      }

      var rotatedSquareCount = 0;

      // Search down and to the right for second points to see if it can make a rotated square
      for (int i = row + 1; i < lines.Length; i++)
      {
         for (int j = col + 1; j < lines[0].Length; j++)
         {
            if (IsRotatedSquare(row, col, i - row, j - col, lines))
            {
               rotatedSquareCount++;
            }
         }
      }

      return rotatedSquareCount;
   }

   private static bool IsRotatedSquare(int i, int j, int dy, int dx, string[] lines)
   {
      var a = (i, j);
      var b = (i: a.i + dy, j: a.j + dx);
      var c = (i: b.i + dx, j: b.j - dy);
      var d = (i: c.i - dy, j: c.j - dx);


      if (lines[a.i][a.j] != Tree)
      {
         return false;
      }

      if (!TryGet(b.i, b.j, out var bValue) || bValue != Tree)
      {
         return false;
      }

      if (!TryGet(c.i, c.j, out var cValue) || cValue != Tree)
      {
         return false;
      }

      if (!TryGet(d.i, d.j, out var dValue) || dValue != Tree)
      {
         return false;
      }

      return true;

      bool TryGet(int row, int col, out char? value)
      {
         value = null;
         if (InBounds(row, col))
         {
            value = lines[row][col];
            return true;
         }
         return false;
      }

      bool InBounds(int row, int col)
      {
         return row >= 0 && col >= 0 && row < lines.Length && col < lines[0].Length;
      }
   }

}