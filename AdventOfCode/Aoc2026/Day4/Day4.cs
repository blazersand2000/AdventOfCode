using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;

namespace AdventOfCode.Aoc2026.Day4;

public class Day4 : Problem
{
   private const char Tree = '#';


   public override void Run()
   {
      string[] lines = ReadInputFile();

      Console.WriteLine("Part 1:");
      Console.WriteLine(GetTotalNumberOfRequiredInstructions(lines));

      Console.WriteLine("Part 2:");
      Console.WriteLine(GetNumberOfRequiredInstructionsAsSingleBarcode(lines));
   }

   public static int GetTotalNumberOfRequiredInstructions(string[] lines)
   {
      return lines.Sum(l => GetNumberOfRequiredInstructions(l));
   }

   public static int GetNumberOfRequiredInstructionsAsSingleBarcode(string[] lines)
   {
      return GetNumberOfRequiredInstructions(string.Concat(lines));
   }

   public static int GetNumberOfRequiredInstructions(string barcode)
   {
      for (int i = 1; ; i++)
      {
         if (CanReproduceWithInstructionCountOf(i, barcode))
         {
            return i;
         }
      }
   }

   private static bool CanReproduceWithInstructionCountOf(int count, string barcode)
   {
      for (int i = 0; i < count; i++)
      {
         if (barcode.Skip(i).Where((c, i) => i % count == 0).Distinct().Count(c => c != '?') > 1)
         {
            return false;
         }
      }

      return true;
   }

}