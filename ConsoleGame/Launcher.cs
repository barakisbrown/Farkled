using Logic;
using Spectre.Console;

namespace ConsoleGame;

public class Launcher
{
    private const int TargetPoints = 5000;
    private Scoring score = Scoring.Instance;
    private FArray dice;
    
    public Launcher()
    {
        Begin();
    }

    private void Begin()
    { 
        AnsiConsole.Clear();
        AnsiConsole.WriteLine("Welcome to Farkled -- By Matthew Brown");
        AnsiConsole.WriteLine("Currently, this will be a single player game. ");
        AnsiConsole.WriteLine("");
        Helper.DisplayFarkleScoringTable();
        AnsiConsole.WriteLine();
        // TEST
        int[] kind3 = [5, 5, 1,2,4,6];
        dice = new(kind3);
        score.Score(dice);

        Helper.DisplayRolledDice(score.GetScoredString(dice));
        
    }
}