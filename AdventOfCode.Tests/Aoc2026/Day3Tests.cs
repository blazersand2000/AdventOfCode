using System.Collections;
using System.Collections.Generic;

using AdventOfCode.Aoc2026.Day3;

using NUnit.Framework;
using NUnit.Framework.Internal;

namespace AdventOfCode.Tests.Aoc2026;

[TestFixture]
class Day3Tests
{
   private static IEnumerable<TestCaseData> SquareCountTestCases()
   {
      var one = new string[][]
      {
         [
            "#...#",
            ".....",
            ".....",
            ".....",
            "#...#"
         ],
         [
            ".#..#",
            ".....",
            ".....",
            ".#..#",
            "....."
         ],
         [
            ".....",
            ".....",
            ".##..",
            ".##..",
            "....."
         ],
         [
            "#.###",
            ".##.#",
            "##.##",
            ".#.#.",
            ".##.#"
         ],
      };

      var two = new string[][]
      {
         [
            "#..#",
            ".##.",
            ".##.",
            "#..#",
         ],
         [
            "#...#",
            ".....",
            "..#.#",
            ".....",
            "#.#.#",
         ],
         [
            "#...#..",
            ".......",
            "..#...#",
            ".......",
            "#...#..",
            ".......",
            "..#...#",
         ],
         [
            ".##..",
            ".##.#",
            ".....",
            "#.##.",
            "..##."
         ]
      };

      var five = new string[][]
      {
         [
            "#.#.#",
            ".....",
            "#.#.#",
            ".....",
            "#.#.#"
         ]
      };

      var thirty = new string[][]
      {
         [
            "#####",
            "#####",
            "#####",
            "#####",
            "#####"
         ]
      };

      foreach (var map in one)
      {
         // Without the cast, each array element will be passed as a separate argument
         yield return new TestCaseData((object)map).Returns(1);
      }

      foreach (var map in two)
      {
         yield return new TestCaseData((object)map).Returns(2);
      }

      foreach (var map in five)
      {
         yield return new TestCaseData((object)map).Returns(5);
      }

      foreach (var map in thirty)
      {
         yield return new TestCaseData((object)map).Returns(30);
      }
   }

   private static IEnumerable<TestCaseData> SquareIncludingRotatedCountTestCases()
   {
      var one = new string[][]
      {
         [
            "#...#",
            ".....",
            ".....",
            ".....",
            "#...#"
         ],
         [
            ".#...",
            "....#",
            ".....",
            "#....",
            "...#."
         ],
         [
            "..#..",
            ".....",
            "#...#",
            ".....",
            "..#.."
         ],
         [
            "....#..",
            ".......",
            "#......",
            ".......",
            "......#",
            ".......",
            "..#...."
         ],
      };

      var six = new string[][]
      {
         [
            "#..#..#",
            ".......",
            ".......",
            "#..#..#",
            ".......",
            ".......",
            "#..#..#"
         ],
         [
            "..#....",
            "....#..",
            ".#....#",
            "...#...",
            "#....#.",
            "..#....",
            "....#.."
         ]
      };

      var five = new string[][]
      {
         [
            "#.###",
            ".##.#",
            "##.##",
            ".#.#.",
            ".##.#"
         ]
      };

      var oneHundredNinetySix = new string[][]
      {
         [
            "#######",
            "#######",
            "#######",
            "#######",
            "#######",
            "#######",
            "#######"
         ]
      };

      foreach (var map in one)
      {
         // Without the cast, each array element will be passed as a separate argument
         yield return new TestCaseData((object)map).Returns(1);
      }

      foreach (var map in six)
      {
         yield return new TestCaseData((object)map).Returns(6);
      }

      foreach (var map in five)
      {
         yield return new TestCaseData((object)map).Returns(5);
      }

      foreach (var map in oneHundredNinetySix)
      {
         yield return new TestCaseData((object)map).Returns(196);
      }
   }

   [SetUp]
   public void Setup()
   {
   }

   [Test]
   [TestCaseSource(nameof(SquareCountTestCases))]
   public int CountSquares(string[] lines)
   {
      return Day3.CountSquares(lines);
   }

   [Test]
   [TestCaseSource(nameof(SquareIncludingRotatedCountTestCases))]
   public int CountSquaresIncludingRotated(string[] lines)
   {
      return Day3.CountSquaresIncludingRotated(lines);
   }

}