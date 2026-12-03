using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;

namespace AdventOfCode.Aoc2026.Day1;

public class Day1 : Problem
{
    public override void Run()
    {
        string[] lines = ReadInputFile();

        Console.WriteLine("Part 1:");
        // Console.WriteLine(GetThreeMostCommonMultiplied(lines));
    }

    // public static int GetThreeMostCommonMultiplied(string[] lines)
    // {
    //     var rotations = GetRotations(lines);

    //     var numberOfTimesEndingAtZero = 0;
    //     uint current = 50;

    //     foreach (var rotation in rotations)
    //     {
    //         current = Rotate(current, rotation);
    //         if (current == 0)
    //         {
    //             numberOfTimesEndingAtZero++;
    //         }
    //     }

    //     return numberOfTimesEndingAtZero;
    // }

}