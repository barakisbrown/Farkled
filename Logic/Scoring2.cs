using Spectre.Console;
using System.Text;

namespace Logic;

public class Scoring2 : IScoring
{
    List<ScoredDice> scored = new List<ScoredDice>();
    private int totalPoints;

    private bool straight = false, triplets = false, notScored = false;
    private bool kind3 = false, kind4 = false, kind5 = false, kind6 = false;
    private bool _3pairs = false, _4kindWPair = false;
    
    public Scoring2()
    {
     
    }

    public int Points => totalPoints;
    public bool Straight => straight;

    public bool Triplets => triplets;

    public bool Farkle => notScored;

    public bool Kind3 => kind3;

    public bool Kind4 => kind4;

    public bool Kind5 => kind5;

    public bool Kind6 => kind6;

    public bool FourKindWPair => _4kindWPair;

    public bool ThreePairs => _3pairs;

    public string[] GetScoredString()
    {
        List<string> build = new();
        for(int idx = 0;idx < scored.Count; idx++)
        {
            build.Add(scored[idx].ToString());
        }
        return build.ToArray();
    }

    public int[] GetScoredNumbers()
    {
        List<int> numbers = new();
        for (int idx = 0;idx < scored.Count; idx++)
        {
            numbers.Add(scored[idx].Number);
        }
        return numbers.ToArray();
    }

    public static bool IsStraight(FArray dice)
    {
        int[] check = dice.GetDice();
        check.Sort();
        for (int idx = 1; idx < check.Length; idx++)
        {
            if (check[idx] != check[idx - 1] + 1)
                return false;
        }
        return true;
    }

    public void ScoreStraight(FArray dice)
    {
        int[] check = dice.GetDice();
        check.Sort();
        for (int idx = 1; idx < check.Length; idx++)
        {
            if (check[idx] != check[idx - 1] + 1)
                return;
        }
        // Score the points
        straight = true;
        totalPoints = 1500;
        // Now generate results to show this to player
        for (int idx = 0; idx < dice.Size; idx++)
        {
            scored.Add(new()
            {
                Number = dice[0],
                Scored = true
            });
        } 
    }
}


internal class ScoredDice()
{
    private int numberRolled;
    private bool isScored;
    public int Number { get => numberRolled; set => numberRolled = value; }
    public bool Scored { get => isScored; set => isScored = value; }

    public override string ToString()
    {
        if (isScored)
            return $"[{IScoring.color}]{numberRolled}[/]";
        else
            return $"{numberRolled}";
    }
}