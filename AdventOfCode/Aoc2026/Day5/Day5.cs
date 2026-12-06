using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;

using AdventOfCode.Aoc2024.Day13;

using Microsoft.CodeAnalysis;

namespace AdventOfCode.Aoc2026.Day5;

public class Day5 : Problem
{
   private const char Tree = '#';


   public override void Run()
   {
      string[] lines = ReadInputFile();

      Console.WriteLine("Part 1:");
      Console.WriteLine(GetSumOfEveryNumberReachableInAtMostThreeButtonPresses(lines[0]));

      Console.WriteLine("Part 2:");
      Console.WriteLine(GetSumOfEveryNumberReachableInAnyNumberOfButtonPresses(lines[0]));
   }

   public static int GetSumOfEveryNumberReachableInAtMostThreeButtonPresses(string line)
   {
      var buttons = ExtractButtons(line);

      var reachable = FindAllNumbersReachableInNButtonPresses(3, ["0"], buttons);

      return reachable.Sum(int.Parse);
   }

   public static int GetSumOfEveryNumberReachableInAnyNumberOfButtonPresses(string line)
   {
      var buttons = ExtractButtons(line);

      var reachable = FindAllNumbersReachableInAnyNumberOfButtonPresses(["0"], buttons);

      return reachable.Sum(int.Parse);
   }

   private static HashSet<string> FindAllNumbersReachableInNButtonPresses(int n, HashSet<string> seen, IEnumerable<Func<string, string>> buttons)
   {
      for (int i = 0; i < n; i++)
      {
         foreach (var num in seen.ToHashSet())
         {
            foreach (var button in buttons)
            {
               seen.Add(button(num));
            }
         }
      }

      return seen;
   }

   private static HashSet<string> FindAllNumbersReachableInAnyNumberOfButtonPresses(HashSet<string> seen, IEnumerable<Func<string, string>> buttons)
   {
      while (true)
      {
         var previousSeen = seen.ToHashSet();
         foreach (var num in previousSeen)
         {
            foreach (var button in buttons)
            {
               var result = button(num);
               if (result.Length <= 4)
               {
                  seen.Add(button(num));
               }
            }
         }
         if (previousSeen.Count == seen.Count)
         {
            return seen;
         }
      }
   }

   private static IEnumerable<Func<string, string>> ExtractButtons(string buttonsText)
   {
      var buttons = buttonsText.Split(' ').Select(b => b.Trim(['[', ']']));

      foreach (var button in buttons)
      {
         yield return button switch
         {
            _ when int.TryParse(button, out var value) => current => $"{(current == "0" ? "" : current)}{button}",
            ['*', .. var multiplier] => current => (int.Parse(current) * int.Parse(multiplier)).ToString(),
            ['/', .. var divisor] => current => (int.Parse(current) / int.Parse(divisor)).ToString(),
            _ when button.Split("->") is [var oldValue, var newValue] => current => current.Replace(oldValue, newValue),
            "oct" => current => Convert.ToString(int.Parse(current), 8),
            "bksp" => current => current.Length > 1 ? current[..^1] : "0",
            _ => throw new InvalidOperationException($"'{button}' could not be parsed as a button!")
         };
      }
   }

}