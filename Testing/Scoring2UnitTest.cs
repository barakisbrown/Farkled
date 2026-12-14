using Logic;
using Spectre.Console;

namespace Testing;

public class Scoring2UnitTest
{
    private Scoring2 score = new Scoring2();
    private FArray dice = new FArray();
    private readonly int[] straight = [2, 1, 4, 3, 6, 5];

    [Test]
    public void CheckIfStraightIsTrue()
    {
        dice = new FArray(straight);
        var retResult = Scoring2.IsStraight(dice);
        Assert.That(retResult, Is.True);
    }

    [Test]
    public void CheckStraightScoringIs1500()
    {

        dice = new FArray(straight);
        score.ScoreStraight(dice);
        var stright = score.Straight;
        var correctPoints = score.Points;
        using (Assert.EnterMultipleScope())
        {
            Assert.That(stright, Is.True);
            Assert.That(correctPoints, Is.EqualTo(1500));
        }
    }

    [Test]
    public void CheckStraightScoredNumbersIs6()
    {
        dice = new FArray(straight);
        score.ScoreStraight(dice);
        var length = score.GetScoredNumbers().Length;
        Assert.That(length, Is.EqualTo(6));
    }
}
