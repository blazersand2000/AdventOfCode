using System.Collections;
using System.Collections.Generic;

using AdventOfCode.Aoc2026.Day10;

using NUnit.Framework;
using NUnit.Framework.Internal;

namespace AdventOfCode.Tests.Aoc2026;

[TestFixture]
class Day10Tests
{
   readonly string[] testData =
   [
		"###################",
		"#@#...#@....#@....#",
		"#.#.#.#.###.#.#####",
		"#...#.#.#.#.#.#...#",
		"#.#####.#.#.#.#.#.#",
		"#....S#...#S#...#S#",
		"###################",
		"",
		"#########################",
		"#@..#.#@....#@..#.#@....#",
		"#.###.#.#####.#.#.#####.#",
		"#.....#.#...#.#.#.#.#...#",
		"#####.#.#.###.###.#.#.###",
		"#....S#....S#....S#....S#",
		"#########################",
		"",
		"#########################",
		"#@..#...#@....#.#@......#",
		"#.#.#.#.#.#####.#.#.#####",
		"#.#...#.#.#.....#.#.....#",
		"#.#######.#.###.#.#####.#",
		"#...#...#.#...#.#.#...#.#",
		"#.#.#.###.###.#.#.###.#.#",
		"#.#....S#.....#S#...#..S#",
		"#########################",
		"#########################",
   ];

   [SetUp]
   public void Setup()
   {
   }

   [Test]
	public void MinimumInstructionsRequiredForEachRegionMultiplied()
   {
      var result = Day10.MinimumInstructionsRequiredForEachRegionMultiplied(testData);
		
		Assert.AreEqual(48384, result);
   }
}