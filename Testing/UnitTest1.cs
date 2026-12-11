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
        private readonly int[] threePairs = [1, 3, 5, 3, 1, 5];
        private readonly int[] maxScore = [1, 1, 1, 1, 1, 1];
        private readonly int[] almostMax = [1, 1, 1, 1, 1, 5];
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
            Assert.That(score.Points, Is.EqualTo(1500));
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
            int total = score.Points;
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
            int total = score.Points;
            bool IsTriplet = score.Triplets;
            using (Assert.EnterMultipleScope())
            {
                Assert.That(total, Is.EqualTo(2500));
                Assert.That(IsTriplet, Is.True);
            }

        }

        [Test]
        public void Check3PairLogic()
        {
            dice = new FArray(threePairs);
            score.Score(dice);
            int total = score.Points;
            bool correct = score.ThreePairs;
            using (Assert.EnterMultipleScope())
            {
                Assert.That(total, Is.EqualTo(1500));
                Assert.That(correct, Is.True);
            }
        }

        [Test]
        public void Check6ofKindScoring()
        {
            dice = new FArray(maxScore);
            score.Score(dice);
            int total = score.Points;
            bool right = score.Kind6;
            using (Assert.EnterMultipleScope())
            {
                Assert.That(total, Is.EqualTo(3000));
                Assert.That(right, Is.True);
            }
        }

        [Test]
        public void Check5ofKindScoring()
        {
            dice = new FArray(almostMax);
            score.Score(dice);
            int total = score.Points;
            bool right = score.Kind5;
            using (Assert.EnterMultipleScope())
            {
                Assert.That(total, Is.EqualTo(2050));
                Assert.That(right, Is.True);
            }
        }

    }
}
