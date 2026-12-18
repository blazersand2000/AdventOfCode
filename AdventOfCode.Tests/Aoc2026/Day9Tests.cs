using System.Collections;
using System.Collections.Generic;

using AdventOfCode.Aoc2026.Day9;

using NUnit.Framework;
using NUnit.Framework.Internal;

namespace AdventOfCode.Tests.Aoc2026;

[TestFixture]
class Day9Tests
{
   static IEnumerable<TestCaseData> Part1TestData()
   {
      yield return new TestCaseData((object)new[]
      {
         "...#..",
         "......",
         "F...F.",
         "L..7..",
         "......",
         "...#.."
      }).Returns(290521);
      yield return new TestCaseData((object)new[]
      {
         "F-7",
         "|#|",
         "L-J"
      }).Returns(50104);
      yield return new TestCaseData((object)new[]
      {
         "..........",
         ".|.F..|...",
         "..|....-..",
         "...L.F-..J",
         "L...#...-.",
         ".....-...|",
         "..7#L..|..",
         "|.........",
         "..||..-.-.",
         ".........."
      }).Returns(1853455);
   }

   static IEnumerable<TestCaseData> Part2TestData()
   {
      yield return new TestCaseData((object)new[]
      {
         "F-7#F7",
         "L.....",
         "F..JF.",
         "L..7..",
         "F.....",
         "L-J#LJ"
      }).Returns(662985);
      yield return new TestCaseData((object)new[]
      {
         "F7F-.....7",
         "|||F..|L..",
         "..||FJL-..",
         "...LJF-..J",
         "L..7#L..-7",
         "F..JF-.F7|",
         "|F7#L..|||",
         "|||F...JLJ",
         "||||..---7",
         "LJLJL----J"
      }).Returns(2663193);
   }

   [SetUp]
   public void Setup()
   {
   }

   [TestCaseSource(nameof(Part1TestData))]
   public long GetMicroseconds(string[] testData)
   {
      return Day9.GetMicroseconds(testData);
   }

   [TestCaseSource(nameof(Part2TestData))]
   public long GetMicrosecondsOfFullyRepairedMainboard(string[] testData)
   {
      return Day9.GetMicrosecondsOfFullyRepairedMainboard(testData);
   }
}