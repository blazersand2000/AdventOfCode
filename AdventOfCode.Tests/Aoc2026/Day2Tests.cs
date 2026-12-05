using AdventOfCode.Aoc2026.Day2;

using NUnit.Framework;

namespace AdventOfCode.Tests.Aoc2026;

[TestFixture]
class Day2Tests
{
   [SetUp]
   public void Setup()
   {
   }

   [Test]
   [TestCase("obbvb", ExpectedResult = 16)]
   [TestCase("roygbv", ExpectedResult = 11)]
   [TestCase("vbgyor", ExpectedResult = 30)]
   [TestCase("vvvvvv", ExpectedResult = 35)]
   public int GetDistance(string program)
   {
      return Day2.GetDistance(program);
   }

   [Test]
   [TestCase("rybryb", ExpectedResult = 32)]
   [TestCase("vrvbvg", ExpectedResult = 33)]
   [TestCase("groovyyoyo", ExpectedResult = 55)]
   [TestCase("roygbvroygbvroygbv", ExpectedResult = 103)]
   public int GetDistanceWithRearrangedProgram(string program)
   {
      return Day2.GetDistanceWithRearrangedProgram(program);
   }

}