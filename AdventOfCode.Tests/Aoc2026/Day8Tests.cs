using AdventOfCode.Aoc2026.Day8;

using NUnit.Framework;
using NUnit.Framework.Internal;

namespace AdventOfCode.Tests.Aoc2026;

[TestFixture]
class Day8Tests
{
   readonly string[] testData =
   [
      "Seed: abcde",
      "Password start: 60",
      "Password length: 8"
   ];

   [SetUp]
   public void Setup()
   {
   }

   [Test]
   public void GetPassPasswordWord()
   {
      var result = Day8.GetPassPasswordWord(testData);

      Assert.AreEqual("dceacbed", result);
   }

   [Test]
   [TestCase(0, 5, 0, 0)]
   [TestCase(4, 5, 0, 4)]
   [TestCase(5, 5, 1, 0)]
   [TestCase(6, 5, 2, 0)]
   [TestCase(7, 5, 2, 1)]
   [TestCase(8, 5, 3, 0)]
   [TestCase(10, 5, 3, 2)]
   [TestCase(60, 5, 11, 0)]
   [TestCase(70, 5, 11, 10)]
   [TestCase(71, 5, 12, 0)]
   public void GetStepFor(int index, int seedLength, int expectedStep, int expectedStepIndex)
   {
      var result = Day8.GetStepFor(index, seedLength);

      Assert.AreEqual((expectedStep, expectedStepIndex), result);
   }

   [Test]
   [TestCase(false, ExpectedResult = "dceacbed")]
   [TestCase(true, ExpectedResult = "edebcaac")]
   public string GetPassPasswordWord_Improved(bool addOneHundredTrillion)
   {
      return Day8.GetPassPasswordWord_Improved(testData, addOneHundredTrillion);
   }

}