using AdventOfCode.Aoc2026.Day5;

using NUnit.Framework;
using NUnit.Framework.Internal;

namespace AdventOfCode.Tests.Aoc2026;

[TestFixture]
class Day5Tests
{
   readonly string testData = "[9] [*9] [/2] [1->9] [oct] [bksp]";

   [SetUp]
   public void Setup()
   {
   }

   [Test]
   public void GetSumOfEveryNumberReachableInAtMostThreeButtonPresses()
   {
      var result = Day5.GetSumOfEveryNumberReachableInAtMostThreeButtonPresses(testData);

      Assert.AreEqual(4268, result);
   }

   [Test]
   public void GetSumOfEveryNumberReachableInAnyNumberOfButtonPresses()
   {
      var result = Day5.GetSumOfEveryNumberReachableInAnyNumberOfButtonPresses(testData);

      Assert.AreEqual(35332647, result);
   }

}