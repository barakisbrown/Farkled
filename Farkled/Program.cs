using Logic;
using Spectre.Console;

int diceSets = 10;
FArray[] list = new FArray[10];
Scoring score = Scoring.Instance;

for (var i = 0; i < diceSets; i++)
{
    list[i] = new FArray();
}

AnsiConsole.WriteLine("Displaying 10 sets of dice ranging from 1 to 6");

for (var i = 0; i < diceSets; i++)
{
    score.Score(list[i]);
    AnsiConsole.WriteLine($"{i} => {list[i]}  Total Points Scored => {score.POINTS}");
}

AnsiConsole.WriteLine();
AnsiConsole.WriteLine("Removing dice at location 1 and 2 from set #1");
AnsiConsole.WriteLine($"Set #1 has {list[0].Size} dice ");
list[0].Remove(0);
list[0].Remove(1);
AnsiConsole.WriteLine($"Set #1 has {list[0].Size} dice ");
AnsiConsole.WriteLine($"{list[0]}");