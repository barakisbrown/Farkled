namespace Logic;

public interface IScoring
{
    const string color = "#aF0000";
    bool Straight { get; }
    bool Triplets { get; }
    bool Farkle { get; }
    bool Kind3 { get; }
    bool Kind4 { get; }
    bool Kind5 { get; }
    bool Kind6 { get; }
    bool FourKindWPair { get; }
    bool ThreePairs { get; }
}
