using Logic;
using Spectre.Console;

int[] list = [6,6,6,2,4,3];
FArray array = new(list);
AnsiConsole.WriteLine("Dice listed is [6,6,6,2,4,3]");
AnsiConsole.WriteLine($"Farray Listed is {array}");
AnsiConsole.WriteLine("Printing out Farray normal way");
AnsiConsole.Write("Array => ");
for (int idx = 0;idx < array.Size;idx++)
{
    AnsiConsole.Write($"{array[idx]} ");
}
AnsiConsole.WriteLine();

var dups = array.GetDice().GroupBy(n => n)
    .Where(g => g.Count() > 2)
    .Select(g => new { Number = g.Key, Count = g.Count() })
    .ToList();

if (dups.Any())
{
    foreach(var item in dups)
    {
        AnsiConsole.WriteLine($"Number => {item.Number} and Count => {item.Count}");
    }
}