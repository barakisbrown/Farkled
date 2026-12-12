using Logic;
using Spectre.Console;

namespace ConsoleGame;

public class Helper
{
    public static void DisplayFarkleScoringTable()
    {
        var diceTable = new Table()
            .SquareBorder()
            .ShowRowSeparators()
            .Expand();

        var scoreTable = new Table()
            .RoundedBorder()
            .ShowRowSeparators();

        // COLUMNS
        diceTable.AddColumn("ROLLED", col => col.Centered());
        diceTable.AddColumn("POINTS", col => col.Centered());
        // Rows
        diceTable.AddRow("5", "50");
        diceTable.AddRow("1", "100");
        diceTable.AddRow("1 1 1", "1000");
        diceTable.AddRow("2 2 2", "200");
        diceTable.AddRow("3 3 3", "300");
        diceTable.AddRow("4 4 4", "400");
        diceTable.AddRow("5 5 5", "500");
        diceTable.AddRow("6 6 6", "600");

        scoreTable.AddColumn("ROLLED", col => col.Centered());
        scoreTable.AddColumn("POINTS", col => col.Centered());
        scoreTable.AddRow("4 OF KIND", "1000");
        scoreTable.AddRow("5 OF KIND", "2000");
        scoreTable.AddRow("6 OF KIND", "3000");
        scoreTable.AddRow("1-6 STRAIGHT", "1500");
        scoreTable.AddRow("3 PAIRS", "1500");
        scoreTable.AddRow("2 TRIPLETS", "2500");
        scoreTable.AddRow("4 OF KIND WITH PAIR", "1500");

        AnsiConsole.Write(new Columns(diceTable, scoreTable));
    }

    public static void DisplayRolledDice(string[] rolled)
    {
        var rolledTable = new Table()
            .AsciiDoubleHeadBorder();

        int maxNumber = rolled.Length + 1;

        for (int x = 1; x < maxNumber; x++)
        {
            rolledTable.AddColumn(x.ToString());
        }
        rolledTable.AddEmptyRow();
        rolledTable.AddRow(rolled);
        AnsiConsole.Write(rolledTable);
    }

}
