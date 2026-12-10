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
    /// <summary>
    /// Determines whether the dice contain exactly three pairs.
    /// Ex: [2,4,3,3,4,2]
    /// </summary>
    /// <param name="dice">The dice values to evaluate.</param>
    /// <returns><see langword="true"/> when the dice contain three distinct values occurring twice each; otherwise, <see
    /// langword="false"/>.</returns>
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
    /// <summary>
    /// A triplet => [2,2,2,5,5,5]
    /// </summary>
    /// <param name="dice">Array of numbers from 1 to 6</param>
    /// <returns>true if it is a triplet and false otherwise</returns>
    private static bool IsTriplets(int[] dice)
    {
        if (dice == null || dice.Length != 6)
        {
            return true;
        }
        else
        {
            var group = dice.GroupBy(n => n).ToList();
            return group.Count == 2 && group.All(g => g.Count() == 3);
        }
    }
    /// <summary>
    /// Resets the scoring totals and scoring flags to their initial values.
    /// </summary>
    /// <remarks>No side effects are applied beyond resetting <c>totalPoints</c>, <c>straight</c>,
    /// <c>triplets</c>, <c>_3Pairs</c>, <c>notScored</c>, and <c>_4KindwPair</c>.</remarks>
    private void ResetValues()
    {
        totalPoints = 0;
        straight = triplets = _3Pairs = false;
        notScored = _4KindwPair =  false;
    }

    private void ScoreKinds(int[] dice)
    {
        if (dice == null || dice.Length < 3)
            return;
        else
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
    }

    private void Score1OR5(int[] dice)
    {
        for (int idx = 0; idx < dice.Length; idx++)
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
            else if (IsTriplets(dice.GetDice()))
            {
                triplets = true; 
                totalPoints += 2500;
            }
            else if (Is4KindAndPair(dice.GetDice()))
            {
                _4KindwPair = true;
                totalPoints += 1500;
            }
            else if (Is3Pairs(dice.GetDice()))
            {
                _3Pairs = true;
                totalPoints += 1500;
            }           
            else if (IsKinds(dice.GetDice()))
            {
                ScoreKinds(dice.GetDice());
            }
            else
            {
                Score1OR5(dice.GetDice());
                // CHECK FOR FARKLE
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
                else
                {
                    Score1OR5(dice.GetDice());
                }
            }
            else
            {
                Score1OR5(dice.GetDice());
            }

            if (totalPoints == 0) notScored = true;
        }
    }
}
