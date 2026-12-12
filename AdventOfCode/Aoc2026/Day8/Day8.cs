using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

using Microsoft.CodeAnalysis;

namespace AdventOfCode.Aoc2026.Day8;

public class Day8 : Problem
{
   public override void Run()
   {
      string[] lines = ReadInputFile();

      Console.WriteLine("Part 1:");
      Console.WriteLine(GetPassPasswordWord(lines));

      Console.WriteLine("Part 2:");
      Console.WriteLine(GetPassPasswordWord_Improved(lines));
   }

   public static string GetPassPasswordWord(string[] lines)
   {
      var (seed, passwordStart, passwordLength) = ParseParamaters(lines);

      return GetPassword(1, seed, passwordStart, passwordLength);
   }

   public static string GetPassPasswordWord_Improved(string[] lines, bool addOneHundredTrillion = true)
   {
      var (seed, originalPasswordStart, passwordLength) = ParseParamaters(lines);

      var passwordStart = originalPasswordStart + (addOneHundredTrillion ? 100_000_000_000_000L : 0);

      var password = new StringBuilder(passwordLength);

      for (long i = passwordStart; i < passwordStart + passwordLength; i++)
      {
         int index = GetPasswordLetterIndex(seed.Length, i);
         password.Append(seed[index]);
      }

      return password.ToString();
   }

   private static (string seed, int passwordStart, int passwordLength) ParseParamaters(string[] lines)
   {
      var seed = lines[0].Split()[1];
      var passwordStart = int.Parse(lines[1].Split()[2]) - 1;
      var passwordLength = int.Parse(lines[2].Split()[2]);

      return (seed, passwordStart, passwordLength);
   }

   private static string GetPassword(int step, string current, int start, int length)
   {
      if (current.Length >= start + length)
      {
         return current.Substring(start, length);
      }

      var append = string.Concat(current.Substring(step - 1, step).Reverse());
      var next = current + append;

      return GetPassword(step + 1, next, start, length);
   }

   private static int GetPasswordLetterIndex(int seedLength, long index)
   {
      while (index >= seedLength)
      {
         var (step, stepIndex) = GetStepFor(index, seedLength);

         index = step - 1 + (step - stepIndex - 1);
      }

      if ((int)index == 26534396)
      {
         Console.WriteLine("hmmmm");
      }


      return (int)index;
   }

   public static (int step, long stepIndex) GetStepFor(long index, int seedLength)
   {
      if (index < seedLength)
      {
         return (0, index);
      }

      var sum = index - seedLength + 1;
      var step = (long)Math.Ceiling((-1 + Math.Sqrt(1 + 8 * sum)) / 2);
      var stepIndex = index - (seedLength + ((step - 1) * step / 2));

      return ((int)step, stepIndex);
   }

}