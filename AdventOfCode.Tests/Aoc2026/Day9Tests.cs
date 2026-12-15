using System.Collections;
using System.Collections.Generic;

using AdventOfCode.Aoc2026.Day9;

using NUnit.Framework;
using NUnit.Framework.Internal;

namespace AdventOfCode.Tests.Aoc2026;

[TestFixture]
class Day9Tests
{
   static IEnumerable<TestCaseData> TestData()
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

   [SetUp]
   public void Setup()
   {
   }

   [TestCaseSource(nameof(TestData))]
   public long GetMicroseconds(string[] testData)
   {
      return Day9.GetMicroseconds(testData);
   }
}