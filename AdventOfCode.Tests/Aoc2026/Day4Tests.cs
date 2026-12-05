using AdventOfCode.Aoc2026.Day4;

using NUnit.Framework;
using NUnit.Framework.Internal;

namespace AdventOfCode.Tests.Aoc2026;

[TestFixture]
class Day4Tests
{
   [SetUp]
   public void Setup()
   {
   }

   [Test]
   [TestCase("rgbrgbrgbr", ExpectedResult = 3)]
   [TestCase("?rv", ExpectedResult = 2)]
   [TestCase("o??v???y", ExpectedResult = 5)]
   [TestCase("??bg?v??", ExpectedResult = 4)]
   [TestCase("??b?????", ExpectedResult = 1)]
   [TestCase("???", ExpectedResult = 1)]
   public int GetNumberOfRequiredInstructions(string barcode)
   {
      return Day4.GetNumberOfRequiredInstructions(barcode);
   }

   [Test]
   public void GetNumberOfRequiredInstructionsAsSingleBarcode()
   {
      string[] testData =
      [
         "rro??",
         "?g",
         "?g???",
         "??r?????",
         "??g?",
         "??",
         "yy?v?o",
         "???v",
         "b?g??",
         "?y??v?or",
         "????r?o",
         "??",
         "?????",
         "?r??v?r"
      ];

      var result = Day4.GetNumberOfRequiredInstructionsAsSingleBarcode(testData);

      Assert.AreEqual(16, result);
   }

}