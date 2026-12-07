using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

using Microsoft.CodeAnalysis;

namespace AdventOfCode.Aoc2026.Day6;

public class Day6 : Problem
{
   public override void Run()
   {
      string[] lines = ReadInputFile();

      Console.WriteLine("Part 1:");
      Console.WriteLine(GetMiddleLightId(lines));

      Console.WriteLine("Part 2:");
      Console.WriteLine(string.Concat(GetCoordinatesOfLight(lines, 2026, (47, 30), (29, 59), (56, 35)).ToString().Where(c => !(new char[] { '(', ')', ' ' }).Contains(c))));
   }

   public static int GetMiddleLightId(string[] lines)
   {
      int[][] adjacencies = BuildAdjacencyMatrix(lines);

      while (adjacencies.Count(a => a.Sum() == 4) > 1)
      {
         var connectionsToRemove = new List<(int, int)>();
         for (int i = 1; i < adjacencies.Length; i++)
         {
            var connections = ConnectionsTo(i, adjacencies).ToList();
            if (connections.Count < 4)
            {
               connectionsToRemove.AddRange(connections.Select(c => (c, i)));
            }
         }

         foreach (var (a, b) in connectionsToRemove)
         {
            RemoveConnection(a, b, adjacencies);
         }
      }

      for (int i = 1; i < adjacencies.Length; i++)
      {
         if (ConnectionsTo(i, adjacencies).Count() == 4)
         {
            return i;
         }
      }

      return -1;
   }

   public static (int, int) GetCoordinatesOfLight(string[] lines, int id, (int, int) coordinate1, (int, int) coordinate2, (int, int) coordinate3)
   {
      var distinctIdCount = string.Join(',', lines).Split('-', ',').Distinct().Count();
      var gridSize = (int)Math.Sqrt(distinctIdCount);
      int[][] initialGrid = Enumerable.Range(0, gridSize).Select(_ => new int[gridSize]).ToArray();
      int[][] adjacencies = BuildAdjacencyMatrix(lines);

      var middle = gridSize / 2;
      initialGrid[middle][middle] = GetMiddleLightId(lines);
      var initialUnvisited = new Queue<(int, int)>();
      initialUnvisited.Enqueue((middle, middle));
      var gridStateGrids = new Dictionary<string, List<int[][]>>();

      var allGrids = FindAllGrids(initialGrid, initialUnvisited, gridStateGrids, adjacencies);

      // var anyDupes = false;

      // for (int i = 0; i < allGrids.Count - 1; i++)
      // {
      //    for (int j = i + 1; j < allGrids.Count; j++)
      //    {
      //       if (AreSameGrid(allGrids.ElementAt(i), allGrids.ElementAt(j)))
      //       {
      //          anyDupes = true;
      //       }
      //    }
      // }

      foreach (var grid in allGrids)
      {
         var myCoordinate1 = FindCoordinateOfValue(1, grid);
         var myCoordinate2 = FindCoordinateOfValue(2, grid);
         var myCoordinate3 = FindCoordinateOfValue(3, grid);

         var dx = coordinate1.Item1 - myCoordinate1.Item1;
         var dy = coordinate1.Item2 - myCoordinate1.Item2;

         if (myCoordinate2.Item1 + dx == coordinate2.Item1 && myCoordinate2.Item2 + dy == coordinate2.Item2 && myCoordinate3.Item1 + dx == coordinate3.Item1 && myCoordinate3.Item2 + dy == coordinate3.Item2)
         {
            var myCoordinate2026 = FindCoordinateOfValue(id, grid);
            return (myCoordinate2026.Item1 + dx, myCoordinate2026.Item2 + dy);
         }
      }

      throw new InvalidOperationException();
   }

   private static string GetGridStateKey(int[][] gridState)
   {
      return string.Join(',', gridState.SelectMany(g => g));
   }

   private static (int, int) FindCoordinateOfValue(int value, int[][] currentGrid)
   {
      for (int i = 0; i < currentGrid.Length; i++)
      {
         for (int j = 0; j < currentGrid.Length; j++)
         {
            if (currentGrid[i][j] == value)
            {
               return (i, j);
            }
         }
      }

      throw new InvalidOperationException();
   }

   private static List<int[][]> FindAllGrids(int[][] currentGrid, Queue<(int, int)> unvisited, Dictionary<string, List<int[][]>> gridStateGridsMemo, int[][] adjacencies)
   {
      // if (currentGrid.All(r => r.All(c => c != default)))
      // {
      //    return [currentGrid];
      // }

      var memoKey = GetGridStateKey(currentGrid);

      if (gridStateGridsMemo.TryGetValue(memoKey, out var result))
      {
         return result;
      }

      if (unvisited.Count == 0)
      {
         gridStateGridsMemo[memoKey] = [currentGrid];
         return [currentGrid];
      }

      var current = unvisited.Dequeue();

      foreach (var neighbor in GetNeighbors(currentGrid, current).Where(n => currentGrid[n.Item1][n.Item2] == default))
      {
         if (!unvisited.Contains(neighbor))
         {
            unvisited.Enqueue(neighbor);
         }
      }

      // The middle
      if (currentGrid[current.Item1][current.Item2] != default)
      {
         return FindAllGrids(currentGrid, unvisited, gridStateGridsMemo, adjacencies);
      }

      var candidates = GetCandidateIds(currentGrid, current, adjacencies);

      if (candidates.Count == 0)
      {
         gridStateGridsMemo[GetGridStateKey(currentGrid)] = [];
         return [];
      }

      var foundGrids = new List<int[][]>();
      foreach (var candidate in candidates)
      {
         var newGrid = CloneGrid(currentGrid);
         newGrid[current.Item1][current.Item2] = candidate;
         result = FindAllGrids(newGrid, new Queue<(int, int)>(unvisited), gridStateGridsMemo, adjacencies);
         foundGrids.AddRange(result);
      }

      gridStateGridsMemo[memoKey] = foundGrids;
      return foundGrids;
   }

   private static HashSet<int> GetCandidateIds(int[][] currentGrid, (int, int) currentCoordinate, int[][] adjacencies)
   {
      var neighbors = GetNeighbors(currentGrid, currentCoordinate).Select(n => currentGrid[n.Item1][n.Item2]).Where(n => n != default);
      var neighborConnections = neighbors.Select(n => ConnectionsTo(n, adjacencies).ToHashSet());
      var candidates = new HashSet<int>();
      foreach (var connections in neighborConnections)
      {
         if (candidates.Count == 0)
         {
            candidates.UnionWith(connections);
         }
         else
         {
            candidates.IntersectWith(connections);
         }
      }

      return candidates.Where(c => !currentGrid.SelectMany(n => n).Contains(c)).ToHashSet();
   }

   private static List<(int, int)> GetNeighbors(int[][] currentGrid, (int, int) currentCoordinate)
   {
      List<(int, int)> possibleNeighbors =
      [
         (currentCoordinate.Item1 + 1, currentCoordinate.Item2),
         (currentCoordinate.Item1 - 1, currentCoordinate.Item2),
         (currentCoordinate.Item1, currentCoordinate.Item2 + 1),
         (currentCoordinate.Item1, currentCoordinate.Item2 - 1)
      ];

      return possibleNeighbors.Where(n => n.Item1 >= 0 && n.Item2 >= 0 && n.Item1 < currentGrid.Length && n.Item2 < currentGrid.Length).ToList();
   }

   private static int[][] CloneGrid(int[][] grid)
   {
      return grid.Select(r => r.ToArray()).ToArray();
   }

   private static bool AreSameGrid(int[][] a, int[][] b)
   {
      for (int i = 0; i < a.Length; i++)
      {
         for (int j = 0; j < a.Length; j++)
         {
            if (a[i][j] != b[i][j])
            {
               return false;
            }
         }
      }

      return true;
   }

   private static int[][] BuildAdjacencyMatrix(string[] lines)
   {
      var max = string.Join(',', lines).Split('-', ',').Max(int.Parse);

      var adjacencies = Enumerable.Range(0, max + 1).Select(_ => new int[max + 1]).ToArray();

      foreach (var line in lines)
      {
         var parts = line.Split('-');
         foreach (var (a, b) in parts[1].Split(',').Select(n => (int.Parse(parts[0]), int.Parse(n))))
         {
            AddConnection(a, b, adjacencies);
         }
      }

      return adjacencies;
   }

   private static void AddConnection(int a, int b, int[][] adjacencies)
   {
      adjacencies[a][b] = 1;
      adjacencies[b][a] = 1;
   }

   private static void RemoveConnection(int a, int b, int[][] adjacencies)
   {
      adjacencies[a][b] = 0;
      adjacencies[b][a] = 0;
   }

   private static IEnumerable<int> ConnectionsTo(int a, int[][] adjacencies)
   {
      for (int i = 1; i < adjacencies.Length; i++)
      {
         if (adjacencies[a][i] == 1)
         {
            yield return i;
         }
      }
   }

}