using Spectre.Console;
namespace Logic;

public sealed class Scoring : IScoring
{
    private static readonly Lazy<Scoring> _instance =
        new Lazy<Scoring>(() => new Scoring());

    private bool kind3 = false, kind4 = false, kind5 = false, kind6 = false;
    private bool straight = false;
    private bool triplets = false;
    private bool _3Pairs = false;
    private bool _4KindwPair = false;
    private bool notScored = false;
    private int totalPoints = 0;

    public int POINTS => totalPoints;
    
    public static Scoring Instance => _instance.Value;

    public bool Triplets => triplets;

    public bool Kind3 => kind3;

    public bool Kind4 => kind4;

    public bool Kind5 => kind5;

    public bool Kind6 => kind6;

    public bool Straight => straight;

    public bool Farkle => notScored;

    public bool FourKindWPair => _4KindwPair;

    public bool ThreePairs => _3Pairs;

    private Scoring() { }

    private void ScoreStraight(FArray dice)
    {
        int []check = dice.GetDice();                
        check.Sort();                     
        for (var index = 1; index < check.Length; index++)
        {
            if (check[index] != check[index - 1] + 1)
                return;
        }
        straight = true;
        totalPoints = 1500;
    }

    /// <summary>
    /// Determines whether the dice contain exactly three pairs.
    /// Ex: [2,4,3,3,4,2]
    /// </summary>
    /// <param name="dice">The dice values to evaluate.</param>
    /// <returns><see langword="true"/> when the dice contain three distinct values occurring twice each; otherwise, <see
    /// langword="false"/>.</returns> 
    private void Score3Pairs(FArray dice)
    {     
        var counts = dice.GetDice()
            .GroupBy(n => n)
            .Select(g => g.Count())
            .ToList();

        if (counts.Count == 3 && counts.All(c => c == 2))
        {
            _3Pairs = true;
            totalPoints += 1500;
        }
    }

    private void Score4KindAndPair(FArray dice)
    {
        var counts = dice.GetDice()
            .GroupBy(n => n)
            .Select(g => g.Count())
            .ToList();

        bool result = counts.Count == 2 && counts.Contains(4)
            && counts.Contains(2);

        if (result)
        {
            _4KindwPair = true;
            totalPoints = 1500;
        }
    }
    /// <summary>
    /// A triplet => [2,2,2,5,5,5]
    /// </summary>
    /// <param name="dice">Array of numbers from 1 to 6</param>
    /// <returns>true if it is a triplet and false otherwise</returns>
    private void ScoreTriplets(FArray dice)
    {
        if (dice == null || dice.Size != 6)
        {
            return;
        }
        else
        {
            var group = dice.GetDice().GroupBy(n => n).ToList();
            bool result = group.Count == 2 && group.All(g => g.Count() == 3);
            if (result)
            {
                triplets = true;
                totalPoints = 2500;
            }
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

    /// <summary>
    /// Scores three-of-a-kind through six-of-a-kind combinations and remaining ones or fives.
    /// </summary>
    /// <remarks>No kind score is applied when fewer than three dice are provided or no three-or-more
    /// duplicate number is present.</remarks>
    /// <param name="dice">The dice to evaluate.</param>
    private void ScoreKinds(FArray dice)
    {
        if (dice == null || dice.Size < 3)
        {
            return;
        }
        else
        {
            var dups = dice.GetDice()
                 .GroupBy(n => n)
                 .Where(g => g.Count() > 2)
                 .Select(g => new { Number = g.Key, Count = g.Count() })
                 .ToList();

            if (dups.Count != 0)
            {
                int Number = dups[0].Number;
                int KindType = dups[0].Count;
                if (KindType == 3)
                {
                    kind3 = true;
                    totalPoints = (Number == 1) ? 1000 : Number * 100;

                }
                else
                {
                    if (KindType == 4)
                    {
                        kind4 = true;
                        totalPoints = 1000;
                    }
                    else if (KindType == 5)
                    {
                        kind5 = true;
                        totalPoints = 2000;
                    }
                    else if (KindType == 6)
                    {
                        kind6 = true;
                        totalPoints = 3000;
                    }
                }


                List<int> numbers = dice.GetDice().Distinct().ToList();
                numbers.RemoveAll(x => x == Number);

                for (int idx = 0; idx < numbers.Count; idx++)
                {
                    if (numbers[idx] == 1)
                    {
                        totalPoints += 100;
                    }
                    else if (numbers[idx] == 5)
                    {
                        totalPoints += 50;
                    }
                }
            }
        }
    }

    private void Score1OR5(FArray dice)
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

    public void Score(FArray dice)
    {
        if (dice.IsEmpty)
        {
            notScored = true;
            return;
        }
        else
        {
            // ResetValues so that no data is retained between
            // usage of the scoring function
            ResetValues();
            // Scoring Begins
            if (dice.Size == 6)
            {
                ScoreStraight(dice);
                if (!straight)
                {
                    Score4KindAndPair(dice);
                    if (!_4KindwPair)
                    {
                        ScoreTriplets(dice);
                        if (!triplets)
                        {
                            Score3Pairs(dice);
                            if (!_3Pairs)
                            {
                                ScoreKinds(dice);
                            }
                        }
                    }
                }
            }
            else
            {
                if (dice.Size < 3)
                {
                    Score1OR5(dice);
                }
                else
                {
                    ScoreKinds(dice);
                }

            }
            // CHECK FOR FARKLE
            if (totalPoints == 0) notScored = true;
        }
    }
}
