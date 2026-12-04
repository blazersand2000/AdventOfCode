using AdventOfCode.Aoc2026.Day1;

using NUnit.Framework;

namespace AdventOfCode.Tests.Aoc2026;

[TestFixture]
class Day1Tests
{
   readonly string[] testData =
   [
      "57",
      "57",
      "55",
      "57",
      "76",
      "78",
      "57",
      "45",
      "43",
      "78",
      "43",
      "76",
      "43",
      "78",
      "57",
      "45",
      "57",
      "76",
      "43",
      "43",
      "76"
   ];

   [SetUp]
   public void Setup()
   {
   }

   [Test]
   public void GetThreeMostCommonMultiplied()
   {
      var result = Day1.GetThreeMostCommonMultiplied(testData);

      Assert.AreEqual(186276, result);
   }

   [Test]
   public void GetThreeLeastCommonMultiplied()
   {
      var result = Day1.GetThreeLeastCommonMultiplied(testData);

      Assert.AreEqual(193050, result);
   }

}