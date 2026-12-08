using System;
using System.Collections.Generic;
using System.Text;

namespace Logic;

public class Scoring
{
    private bool straight = false;
    private int totalPoints = 0;

    public int POINTS { get => totalPoints; }
    public bool Straight { get => straight; set => straight = value; }

    private bool CheckStraight(int[] dice)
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


    private bool CheckKinds(int[] dice) 
    {
        return dice.GroupBy(n => n).Any(g => g.Count() >= 3);

    }
    public void Score(FArray dice)
    {
        if (CheckStraight(dice.GetDice()))
        {
            Straight = true;
            totalPoints += 1500;
        }
        else if (CheckKinds(dice.GetDice()))
        {
            // TODO: KINDS SCORING LOGIC HERE
        }
        else
        {
            // TODO: Triplets Scoring Logic Here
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
    }
}
