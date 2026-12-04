using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;

namespace AdventOfCode.Aoc2026.Day1;

public class Day1 : Problem
{
   public override void Run()
   {
      string[] lines = ReadInputFile();

      Console.WriteLine("Part 1:");
      Console.WriteLine(GetThreeMostCommonMultiplied(lines));

      Console.WriteLine("Part 2:");
      Console.WriteLine(GetThreeLeastCommonMultiplied(lines));
   }

   public static int GetThreeMostCommonMultiplied(string[] lines)
   {
      var idCounts = GetIdCounts(lines);

      return idCounts.OrderByDescending(idCount => idCount.Value).Take(3).Aggregate(1, (acc, x) => acc * x.Key);
   }

   public static int GetThreeLeastCommonMultiplied(string[] lines)
   {
      var idCounts = GetIdCounts(lines);

      return idCounts.OrderBy(idCount => idCount.Value).Take(3).Aggregate(1, (acc, x) => acc * x.Key);
   }

   private static Dictionary<int, int> GetIdCounts(string[] lines)
   {
      var ids = lines.Select(int.Parse);
      var idCounts = new Dictionary<int, int>();

      foreach (var id in ids)
      {
         idCounts[id] = idCounts.TryGetValue(id, out var count) ? count + 1 : 1;
      }

      return idCounts;
   }
}