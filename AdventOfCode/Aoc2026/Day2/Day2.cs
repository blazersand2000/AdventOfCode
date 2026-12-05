using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;

namespace AdventOfCode.Aoc2026.Day2;

public class Day2 : Problem
{
   public override void Run()
   {
      string[] lines = ReadInputFile();

      Console.WriteLine("Part 1:");
      Console.WriteLine(GetDistance(lines[0]));

      Console.WriteLine("Part 2:");
      Console.WriteLine(GetDistanceWithRearrangedProgram(lines[0]));
   }

   public static int GetDistance(string program)
   {
      var waypoints = "roygbv".ToList();
      var distance = 0;
      var currentIndex = 0;

      foreach (var instruction in program)
      {
         var instructionIndex = waypoints.IndexOf(instruction);
         if (instructionIndex > currentIndex)
         {
            distance += instructionIndex - currentIndex;
         }
         else
         {
            distance += instructionIndex + waypoints.Count - currentIndex;
         }

         currentIndex = instructionIndex;
      }

      return distance;
   }

   public static int GetDistanceWithRearrangedProgram(string program)
   {
      var waypoints = "roygbv".ToList();
      var distance = 0;
      var currentIndex = 0;

      var instructionCounts = new int[waypoints.Count];

      foreach (var instruction in program)
      {
         instructionCounts[waypoints.IndexOf(instruction)] += 1;
      }

      while (true)
      {
         for (int i = waypoints.Count; ; i--)
         {
            if (i == 0)
            {
               return distance;
            }
            
            if (instructionCounts[(currentIndex + i) % waypoints.Count] > 0)
            {
               currentIndex = (currentIndex + i) % waypoints.Count;
               instructionCounts[currentIndex] -= 1;
               distance += i;
               break;
            }
         }
      }
   }

}