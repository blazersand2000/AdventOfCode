using AdventOfCode.Aoc2026.Day6;

using NUnit.Framework;
using NUnit.Framework.Internal;

namespace AdventOfCode.Tests.Aoc2026;

[TestFixture]
class Day6Tests
{
   readonly string[] testData =
   [
      "7-8",
      "6-9,8",
      "1-4,6",
      "5-7,6,2",
      "9-2,4",
      "3-1",
      "8-3"
   ];

   [SetUp]
   public void Setup()
   {
   }

   [Test]
   public void GetMiddleLightId()
   {
      var result = Day6.GetMiddleLightId(testData);

      Assert.AreEqual(6, result);
   }

   [Test]
   public void GetCoordinatesOfLight2026()
   {
      var result = Day6.GetCoordinatesOfLight(testData, 7, (11, 20), (10, 22), (12, 20));

      Assert.AreEqual((12, 22), result);
   }

}