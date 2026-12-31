using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

namespace AdventOfCode.Aoc2026.Day10;

public class Day10 : Problem
{
	public override void Run()
	{
		string[] lines = ReadInputFile();

		Console.WriteLine("Part 1:");
		Console.WriteLine(MinimumInstructionsRequiredForEachRegionMultiplied(lines));

		// Console.WriteLine("Part 2:");
		// Console.WriteLine(GetMicrosecondsOfFullyRepairedMainboard(lines));
	}

	public static long MinimumInstructionsRequiredForEachRegionMultiplied(string[] lines)
	{
		var regions = GetRegions(lines).ToList();
		var numberOfInstructions = regions.Select(GetMinumumNumberOfInstructions);
		var product = numberOfInstructions.Aggregate((acc, n) => acc * n);

		return product;
	}

	private static int GetMinumumNumberOfInstructions(char[][] region)
   {
      var robotCoordinates = GetRobotCoordinates(region);

		var totalInstructions = 0;

		foreach (var robot in robotCoordinates)
		{
			var path = GetPathForShortestPathToShelter(robot, region);
			totalInstructions += path.Count;
		}

		return totalInstructions;
   }

   private static HashSet<Coordinate> GetRobotCoordinates(char[][] region)
   {
      var robotCoordinates = new HashSet<Coordinate>();

		for (int i = 0; i < region.Length; i++)
      {
         for (int j = 0; j < region[0].Length; j++)
         {
            if (region[i][j] == '@')
            {
               robotCoordinates.Add(new Coordinate(i, j));
            }
         }
      }

		return robotCoordinates;
   }

   private static List<Coordinate> GetPathForShortestPathToShelter(Coordinate start, char[][] region)
	{
		var next = new Queue<List<Coordinate>>();
		next.Enqueue([start]);

		while (next.Count != 0)
		{
			var path = next.Dequeue();
			var current = path.Last();
			var currentValue = region[current.Row][current.Col];

			if (currentValue == 'S')
			{
				return path;
			}

			var neighbors = current.Neighbors()
			.Where(n => InBounds(n, region))
			.Where(n => !path.Contains(n))
			.Where(n => new char[] {'.', 'S'}.Contains(region[n.Row][n.Col]));

			foreach (var neighbor in neighbors)
			{
				next.Enqueue([.. path, neighbor]);
			}
		}
		
		throw new InvalidOperationException("We should have found a shelter!");
	}

	private static IEnumerable<char[][]> GetRegions(string[] lines)
	{
		var regionStart = 0;
		for (int i = 0; i < lines.Length; i++)
		{
			if (lines[i] == string.Empty)
			{
				yield return lines[regionStart..i].Select(l => l.ToCharArray()).ToArray();
				regionStart = i + 1;
			}
		}
		yield return lines[regionStart..lines.Length].Select(l => l.ToCharArray()).ToArray();
	}

	private static bool InBounds(Coordinate coordinate, char[][] region)
	{
		return coordinate.Row >= 0 && coordinate.Col >= 0 && coordinate.Row < region.Length && coordinate.Col < region[0].Length; 
	}

	private readonly record struct Coordinate(int Row, int Col)
	{
		public Coordinate Up() => this with { Row = Row - 1 };
		public Coordinate Down() => this with { Row = Row + 1 };
		public Coordinate Left() => this with { Col = Col - 1 };
		public Coordinate Right() => this with { Col = Col + 1 };

		public HashSet<Coordinate> Neighbors() => [Up(), Down(), Left(), Right()];
	}

}