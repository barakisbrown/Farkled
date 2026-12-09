using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logic;

public sealed class Scoring
{
    private static readonly Lazy<Scoring> _instance =
        new Lazy<Scoring>(() => new Scoring());
    private bool straight = false;
    private bool triplets = false;
    private bool _3Pairs = false;
    private bool _4KindwPair = false;
    private bool notScored = false;
    private int totalPoints = 0;

    public int POINTS => totalPoints;
    public bool Straight => straight;
    public bool TRIPLETS => triplets;
    public bool ThreePairs => _3Pairs;
    public bool Farkle => notScored;

    public bool FourKindWPair => _4KindwPair;
    public static Scoring Instance => _instance.Value;

    private Scoring() { }

    private static bool IsStraight(int[] dice)
    {
        int[] check = new int[dice.Length];
        Array.Copy(dice, check, dice.Length);
        check.Sort();
        for (var index = 1; index < check.Length; index++)
        {
            if (check[index] != check[index - 1] + 1)
                return false;
        }
        return true;
    }


    private static bool IsKinds(int[] dice) 
    {
        return dice.GroupBy(n => n).Any(g => g.Count() >= 3);
    }

    private static bool Is3Pairs(int[] dice)
    {     
        var counts = dice
            .GroupBy(n => n)
            .Select(g => g.Count())
            .ToList();

        return counts.Count == 3 && counts.All(c => c == 2);
    }

    private static bool Is4KindAndPair(int[] dice)
    {
        var counts = dice
            .GroupBy(n => n)
            .Select(g => g.Count())
            .ToList();

        return counts.Count == 2 && counts.Contains(4)
            && counts.Contains(2);
    }
    private static bool IsTriplets(int[] dice)
    {
        var counts = dice
            .GroupBy(n => n)
            .Select(g => g.Count())
            .ToList();

        return counts.Count == 3 && counts.All(c => c == 2);
    }

    private void ResetValues()
    {
        totalPoints = 0;
        straight = triplets = _3Pairs = false;
        notScored = _4KindwPair =  false;
    }

    private void ScoreKinds(int[] dice)
    {
        var counts = dice
            .GroupBy(n => n)
            .Select(g => g.Key)
            .ToList();

        int number = counts[0];
        if (number == 1)
        {
            totalPoints = 300;
        }
        else
        {
            totalPoints = number * 100;
        }
    }

    public void Score(FArray dice)
    {
        // ResetValues so that no data is retained between
        // usage of the scoring function
        ResetValues();
        // Scoring Begins
        if (dice.Size == 6)
        {
            if (IsStraight(dice.GetDice()))
            {
                straight = true;
                totalPoints += 1500;
            }
            else if (Is3Pairs(dice.GetDice()))
            {
                AnsiConsole.MarkupLineInterpolated($"[red]3Pair -- HERE[/]");
                _3Pairs = true;
                totalPoints += 1500;
            }
            else if (IsTriplets(dice.GetDice()))
            {
                triplets = true; 
                totalPoints += 2500;
            }            
            else if (Is4KindAndPair(dice.GetDice()))
            {
                AnsiConsole.MarkupLineInterpolated($"[red]4K -- HERE[/]");
                _4KindwPair = true;
                totalPoints += 1500;
            }
            else if (IsKinds(dice.GetDice()))
            {
                ScoreKinds(dice.GetDice());
            }
            else
            {
                for (int idx = 0; idx < dice.Size; idx++)
                {
                    if (dice[idx] == 5)
                    {
                        totalPoints += 50;
                    }
                    else if (dice[idx] == 1)
                    {
                        totalPoints += 100;
                    }
                }

                // CHECK FOR FARKLET
                if (totalPoints == 0) notScored = true;
            }
        }
        else
        {
            // THERE IS LESS THAN 6 DICE IN THE POOL
            if (dice.Size >= 3)
            {
                if (IsKinds(dice.GetDice()))
                {
                    ScoreKinds(dice.GetDice());
                }
            }
            else
            {
                for (int idx = 0; idx < dice.Size; idx++)
                {
                    if (dice[idx] == 5)
                    {
                        totalPoints += 50;
                    }
                    else if (dice[idx] == 1)
                    {
                        totalPoints += 100;
                    }
                }
            }

            if (totalPoints == 0) notScored = true;
        }
    }
}
