using Logic;

namespace Testing
{
    public class Tests
    {
        readonly Scoring score = Scoring.Instance;
        FArray dice;
        private readonly int[] straight = [2, 4, 1, 3, 5, 6];
        private readonly int[] nonStraight = [2, 4, 4, 3, 2, 6];
        private readonly int[] tst4KindPair = [2, 2, 2, 2, 6, 6];
        private readonly int[] farkled = [4, 3, 2];
        private readonly int[] triplet = [2, 5, 2, 5, 2, 5];
        [SetUp]
        public void Setup()
        {
            dice = new FArray();
        }

        [Test]       
        public void CheckForStraightReturnsTrue()
        { 
            dice = new FArray(straight);
            score.Score(dice);
            var result = score.Straight;
            Assert.That(result, Is.True);
        }

        [Test]
        public void CheckForStraightReturnsFalse()
        {
            dice = new FArray(nonStraight);
            score.Score(dice);
            var result = score.Straight;
            Assert.That(result, Is.False);
        }

        [Test]
        public void CheckStraightScoresCorrectly()
        {
            dice = new FArray(straight);
            score.Score(dice);            
            Assert.That(score.POINTS, Is.EqualTo(1500));
        }

        [Test]
        public void InvalidLocationReturnsFalse()
        {
            var result = dice.Remove(-1);
            Assert.That(result, Is.False);
        }

        [Test]
        public void FarkleReturnsTrue3Dice()
        {
            dice = new FArray(farkled);
            score.Score(dice);
            bool IsFarkled = score.Farkle;
            int total = score.POINTS;
            using(Assert.EnterMultipleScope())
            {
                Assert.That(total, Is.EqualTo(0));
                Assert.That(IsFarkled, Is.True);
            }
            
        }

        [Test]
        public void CheckScoring4KindWPair()
        {
            dice = new FArray(tst4KindPair);
            score.Score(dice);
            bool IsRight = score.FourKindWPair;
            Assert.That(IsRight, Is.True);
        }
        [Test]
        public void CheckTripletsScoreCorrectly()
        {
            dice = new FArray(triplet);
            score.Score(dice);
            int total = score.POINTS;
            bool IsTriplet = score.TRIPLETS;
            using (Assert.EnterMultipleScope())
            {
                Assert.That(total, Is.EqualTo(2500));
                Assert.That(IsTriplet, Is.True);
            }

        }
    }
}
