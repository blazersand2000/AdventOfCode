using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace AdventOfCode.Aoc2026.Day9;

public class Day9 : Problem
{
	public override void Run()
	{
		string[] lines = ReadInputFile();

		Console.WriteLine("Part 1:");
		Console.WriteLine(GetMicroseconds(lines));

		Console.WriteLine("Part 2:");
		Console.WriteLine(GetMicrosecondsOfFullyRepairedMainboard(lines));
	}

	public static long GetMicroseconds(string[] lines)
	{
		var grid = lines.Select(l => l.ToCharArray()).ToArray();
		EvaluateDamagedTraces(grid);
		return GetMainboardPrintTime(grid);
	}

	public static long GetMicrosecondsOfFullyRepairedMainboard(string[] lines)
	{
		var grid = lines.Select(l => l.ToCharArray()).ToArray();
		EvaluateDamagedTraces(grid);
		var path = new List<Coordinate>() { new(0, 0), new(0, 1) };
		FindLoop(path, grid, 2);
		return GetMainboardPrintTime(grid);
	}

	private static bool FindLoop(List<Coordinate> path, char[][] grid, int depth)
	{
		if (depth != path.Count)
		{
			Console.WriteLine();
		}

		var start = path[0];
		var previous = path[^2];
		var current = path[^1];

		if (current == start)
		{
			return grid.Sum(r => r.Count(t => t == '.')) == 0;
		}

		if (path[..^1].Contains(current))
		{
			return false;
		}

		// var currentAsNeighbor = GetNeighborsOf(previous, grid).First(n => n.Value.Tile == current);
		// if (currentAsNeighbor.Value.State == NeighborState.Blocks)
		// {
		// 	return false;
		// }

		var currentValue = grid[current.Row][current.Col];

		// if (TrySolveDamagedTile(current, grid, out var solved) && currentValue != solved)
		// {
		// 	return false;
		// }

		// if (!IsValidGrid(grid))
		// {
		// 	return false;
		// }

		if (!IsValid(currentValue, current, grid))
		{
			return false;
		}

		if (!MightBeValidPath(path, grid))
		{
			return false;
		}

		var next = GetNext(previous, current, grid);
		var nextOriginalValue = grid[next.Row][next.Col];

		char[] candidates = nextOriginalValue switch
		{
			//'.' when TrySolveDamagedTile(current, grid, out var candidate) => [candidate],
			'.' => ['|', '-', 'F', '7', 'L', 'J'],
			_ => [nextOriginalValue]
		};

		foreach (var candidate in candidates)
		{
			grid[next.Row][next.Col] = candidate;
			path.Add(next);
			if (FindLoop(path, grid, depth + 1))
			{
				return true;
			}
			//path = path[..^1];
			path.RemoveAt(path.Count - 1);
		}

		grid[next.Row][next.Col] = nextOriginalValue;
		return false;
	}

	private static Coordinate GetNext(Coordinate previous, Coordinate current, char[][] grid)
	{
		var currentValue = grid[current.Row][current.Col];

		var adjacencies = new Dictionary<char, List<Coordinate>>()
		{
			{'|', [current.GetNeighbor(Direction.Up), current.GetNeighbor(Direction.Down)]},
			{'-', [current.GetNeighbor(Direction.Left), current.GetNeighbor(Direction.Right)]},
			{'F', [current.GetNeighbor(Direction.Down), current.GetNeighbor(Direction.Right)]},
			{'7', [current.GetNeighbor(Direction.Left), current.GetNeighbor(Direction.Down)]},
			{'L', [current.GetNeighbor(Direction.Up), current.GetNeighbor(Direction.Right)]},
			{'J', [current.GetNeighbor(Direction.Up), current.GetNeighbor(Direction.Left)]},
		};

		var next = adjacencies[currentValue].First(c => c != previous);

		if (Math.Abs(current.Row - next.Row) + Math.Abs(current.Col - next.Col) != 1)
		{
			Console.WriteLine();
		}

		return next;
	}

	private static void EvaluateDamagedTraces(char[][] grid)
	{
		var pending = new HashSet<Coordinate>();

		for (int i = 0; i < grid.Length; i++)
		{
			for (int j = 0; j < grid[0].Length; j++)
			{
				pending.Add(new Coordinate(i, j));
			}
		}

		while (pending.Count > 0)
		{
			var current = pending.First();
			pending.Remove(current);

			if (grid[current.Row][current.Col] != '.')
			{
				continue;
			}

			if (TrySolveDamagedTile(current, grid, out var solved))
			{
				grid[current.Row][current.Col] = solved;

				foreach (var neighbor in GetNeighborsOf(current, grid).Values.Where(n => n.State == NeighborState.Unknown).Select(n => n.Tile))
				{
					pending.Add(neighbor);
				}
			}

		}
	}

	private static long GetMainboardPrintTime(char[][] grid)
	{
		long total = 0;

		for (int i = 0; i < grid.Length; i++)
		{
			for (int j = 0; j < grid[0].Length; j++)
			{
				total += GetTracePrintTime(new Coordinate(i, j), grid);
			}
		}

		return total;
	}

	private static int GetTracePrintTime(Coordinate tile, char[][] grid)
	{
		var value = grid[tile.Row][tile.Col];
		if (value == '.')
		{
			return 0;
		}

		var basePrintTime = value switch
		{
			'|' => 2,
			'-' => 3,
			'F' => 5,
			'7' => 7,
			'L' => 11,
			'J' => 13,
			_ => 0
		};

		var positionFactor = 1 + tile.Row + tile.Col * 1000;

		return basePrintTime * positionFactor;
	}

	// private static void EvaluateDamagedTrace(Coordinate tile, string[] lines)
	// {
	//    var neighbors = GetNeighborsOf(tile, lines).ToList();
	//    var connected = neighbors.Where(n => n.State == NeighborState.Connected).ToList();

	//    if (connected.Count == 2)
	//    {
	//       var connections = connected.Select(c => c.Direction).ToHashSet();
	//       var trace = connections switch
	//       {
	//          _ when connections.Contains(Direction.Up) && connections.Contains(Direction.Down) => '|',
	//          _ when connections.Contains(Direction.Left) && connections.Contains(Direction.Right) => '-',
	//          _ when connections.Contains(Direction.Right) && connections.Contains(Direction.Down) => 'F',
	//          _ when connections.Contains(Direction.Left) && connections.Contains(Direction.Down) => '7',
	//          _ when connections.Contains(Direction.Right) && connections.Contains(Direction.Up) => 'L',
	//          _ when connections.Contains(Direction.Left) && connections.Contains(Direction.Up) => 'J',
	//       };
	//    }

	// }

	// private static HashSet<Direction> GetConnectionsForTile(Coordinate tile, string[] lines)
	// {
	//    if (!InBounds(tile, lines))
	//    {
	//       return [];
	//    }

	//    var value = lines[tile.Row][tile.Col];

	//    if (value == '.')
	//    {
	//       throw new InvalidOperationException();
	//    }

	//    if (value == '#')
	//    {
	//       return [];
	//    }

	//    return value switch
	//    {
	//       '|' => [Direction.Up, Direction.Down],
	//       '-' => [Direction.Left, Direction.Right],
	//       'F' => [Direction.Right, Direction.Down],
	//       '7' => [Direction.Left, Direction.Down],
	//       'L' => [Direction.Up, Direction.Right],
	//       'J' => [Direction.Up, Direction.Left],
	//       _ => throw new InvalidOperationException()
	//    };
	// }

	private static bool IsValid(char value, Coordinate tile, char[][] grid)
	{
		var neighbors = GetNeighborsOf(tile, grid);
		var up = neighbors[Direction.Up];
		var down = neighbors[Direction.Down];
		var left = neighbors[Direction.Left];
		var right = neighbors[Direction.Right];

		return value switch
		{
			'.' => throw new InvalidOperationException("this should not happen"),
			'|' when !NeighborBlocks(Direction.Up, up.Value) && !NeighborBlocks(Direction.Down, down.Value) && !NeighborConnects(Direction.Left, left.Value) && !NeighborConnects(Direction.Right, right.Value) => true,
			'-' when !NeighborBlocks(Direction.Left, left.Value) && !NeighborBlocks(Direction.Right, right.Value) && !NeighborConnects(Direction.Up, up.Value) && !NeighborConnects(Direction.Down, down.Value) => true,
			'F' when !NeighborBlocks(Direction.Right, right.Value) && !NeighborBlocks(Direction.Down, down.Value) && !NeighborConnects(Direction.Left, left.Value) & !NeighborConnects(Direction.Up, up.Value) => true,
			'7' when !NeighborBlocks(Direction.Left, left.Value) && !NeighborBlocks(Direction.Down, down.Value) && !NeighborConnects(Direction.Up, up.Value) && !NeighborConnects(Direction.Right, right.Value) => true,
			'L' when !NeighborBlocks(Direction.Up, up.Value) && !NeighborBlocks(Direction.Right, right.Value) && !NeighborConnects(Direction.Left, left.Value) && !NeighborConnects(Direction.Down, down.Value) => true,
			'J' when !NeighborBlocks(Direction.Up, up.Value) && !NeighborBlocks(Direction.Left, left.Value) && !NeighborConnects(Direction.Right, right.Value) && !NeighborConnects(Direction.Down, down.Value) => true,
			_ => false
		};

	}

	private static bool MightBeValidPath(List<Coordinate> path, char[][] grid)
	{
		var perimeterCoordinates = OrderedPerimiterCoordinates(grid).ToList();
		var expectedPerimeterCoordinates = perimeterCoordinates.Where(c => grid[c.Row][c.Col] != '#');
		var actualPerimeterCoordinates = path.Where(p => expectedPerimeterCoordinates.Contains(p));

		return expectedPerimeterCoordinates.Zip(actualPerimeterCoordinates).All(p => p.First == p.Second);
	}

	private static IEnumerable<Coordinate> OrderedPerimiterCoordinates(char[][] grid)
	{
		for (int j = 0; j < grid[0].Length - 1; j++)
		{
			yield return new Coordinate(0, j);
		}

		for (int i = 0; i < grid.Length - 1; i++)
		{
			yield return new Coordinate(i, grid[0].Length - 1);
		}

		for (int j = grid[0].Length - 1; j > 0; j--)
		{
			yield return new Coordinate(grid.Length - 1, j);
		}

		for (int i = grid.Length - 1; i > 0; i--)
		{
			yield return new Coordinate(i, 0);
		}
	}

	private static bool IsValidGrid(char[][] grid)
	{
		for (int i = 0; i < grid.Length; i++)
		{
			var upConnectable = 0;
			var downConnectable = 0;
			var unknown = 0;
			for (int j = 0; j < grid[0].Length; j++)
			{
				var value = grid[i][j];
				switch (value)
				{
					case '.':
						unknown++;
						break;
					case '|':
						upConnectable++;
						downConnectable++;
						break;
					case 'F':
					case '7':
						downConnectable++;
						break;
					case 'L':
					case 'J':
						upConnectable++;
						break;
					default:
						break;
				}
			}

			if (unknown == 0 && (upConnectable % 2 != 0 || downConnectable % 2 != 0))
			{
				return false;
			}
		}

		return true;
	}

	private static bool TrySolveDamagedTile(Coordinate tile, char[][] grid, out char damaged)
	{
		var neighbors = GetNeighborsOf(tile, grid);
		var up = neighbors[Direction.Up];
		var down = neighbors[Direction.Down];
		var left = neighbors[Direction.Left];
		var right = neighbors[Direction.Right];

		if ((up.State == NeighborState.Connects && down.State == NeighborState.Connects) || (left.State == NeighborState.Blocks && right.State == NeighborState.Blocks))
		{
			damaged = '|';
			return true;
		}
		if ((left.State == NeighborState.Connects && right.State == NeighborState.Connects) || (up.State == NeighborState.Blocks && down.State == NeighborState.Blocks))
		{
			damaged = '-';
			return true;
		}

		if ((right.State == NeighborState.Connects && down.State == NeighborState.Connects) || (up.State == NeighborState.Blocks && left.State == NeighborState.Blocks))
		{
			damaged = 'F';
			return true;
		}

		if ((left.State == NeighborState.Connects && down.State == NeighborState.Connects) || (up.State == NeighborState.Blocks && right.State == NeighborState.Blocks))
		{
			damaged = '7';
			return true;
		}

		if ((up.State == NeighborState.Connects && right.State == NeighborState.Connects) || (left.State == NeighborState.Blocks && down.State == NeighborState.Blocks))
		{
			damaged = 'L';
			return true;
		}

		if ((up.State == NeighborState.Connects && left.State == NeighborState.Connects) || (right.State == NeighborState.Blocks && down.State == NeighborState.Blocks))
		{
			damaged = 'J';
			return true;
		}

		damaged = default;
		return false;
	}

	private static bool NeighborBlocks(Direction direction, char neighborValue)
	{
		return direction switch
		{
			_ when neighborValue is '#' => true,
			Direction.Up when neighborValue is '-' or 'L' or 'J' => true,
			Direction.Down when neighborValue is '-' or 'F' or '7' => true,
			Direction.Left when neighborValue is '|' or '7' or 'J' => true,
			Direction.Right when neighborValue is '|' or 'F' or 'L' => true,
			_ => false
		};
	}

	private static bool NeighborConnects(Direction direction, char neighborValue)
	{
		return direction switch
		{
			Direction.Up when neighborValue is '|' or 'F' or '7' => true,
			Direction.Down when neighborValue is '|' or 'L' or 'J' => true,
			Direction.Left when neighborValue is '-' or 'F' or 'L' => true,
			Direction.Right when neighborValue is '-' or '7' or 'J' => true,
			_ => false
		};
	}

	// private static bool IsObstruction(Coordinate tile, string[] lines)
	// {
	//    return !InBounds(tile, lines) || lines[tile.Row][tile.Col] == '#';
	// }

	// private static NeighborState CheckNeighbor(Coordinate tile, Direction direction, string[] lines)
	// {
	//    var neighbor = tile.GetNeighbor(direction);

	//    if (!InBounds(neighbor, lines))
	//    {
	//       return NeighborState.Obstructed;
	//    }

	//    var neighborValue = lines[neighbor.Row][neighbor.Col];

	//    if (obstructions[direction].Contains(neighborValue))
	//    {
	//       return NeighborState.Obstructed;
	//    }

	//    if (neighborValue == '.')
	//    {
	//       return NeighborState.Unknown;
	//    }

	//    throw new InvalidOperationException();
	// }

	private static Dictionary<Direction, NeighborContext> GetNeighborsOf(Coordinate tile, char[][] grid)
	{
		var neighbors = new Dictionary<Direction, NeighborContext>();
		foreach (var direction in Enum.GetValues<Direction>())
		{
			var neighbor = tile.GetNeighbor(direction);
			var value = InBounds(neighbor, grid) ? grid[neighbor.Row][neighbor.Col] : '#';
			var state = NeighborBlocks(direction, value) ? NeighborState.Blocks : NeighborConnects(direction, value) ? NeighborState.Connects : NeighborState.Unknown;
			neighbors[direction] = new(neighbor, state, value);
		}

		return neighbors;
	}

	private static bool InBounds(Coordinate tile, char[][] grid)
	{
		return tile.Row >= 0 && tile.Col >= 0 && tile.Row < grid.Length && tile.Col < grid[0].Length;
	}


	private readonly record struct Coordinate(int Row, int Col)
	{
		public Coordinate GetNeighbor(Direction direction)
		{
			return direction switch
			{
				Direction.Up => this with { Row = Row - 1 },
				Direction.Down => this with { Row = Row + 1 },
				Direction.Left => this with { Col = Col - 1 },
				Direction.Right => this with { Col = Col + 1 }
			};
		}
	}

	private readonly record struct NeighborContext(Coordinate Tile, NeighborState State, char Value);

	private enum NeighborState
	{
		Blocks,
		Connects,
		Unknown
	}

	private enum Direction
	{
		Up,
		Down,
		Left,
		Right
	}

}