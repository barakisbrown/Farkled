using System.Text;

namespace Logic;

public class FArray
{
    private readonly List<int> dice = new(6);
    public FArray()
    {
        Generate();
    }

    public FArray(int[] dice)
    {
        for (int i = 0; i < dice.Length; i++)
        {
            this.dice.Add(dice[i]);        
        }
    }

    private void Generate()
    {
        for (int i = 0; i < 6; i++)
        {
            int die = Random.Shared.Next(1, 7);
            dice.Add(die);
        }
    }

    public override string ToString()
    {
        StringBuilder str = new();
        for (var idx = 0; idx < Size; idx++)
        {
            str.Append($"{dice[idx]} ");
        }
        
        return str.ToString().TrimEnd();    
    }

    public string[] GetDiceString() => Array.ConvertAll(dice.ToArray(), x => x.ToString());
    public int[] GetDice() => [.. this.dice];  
    public bool IsEmpty => dice.Count == 0;
    public int Size => dice.Count;

    public bool Remove(int location)
    {
        bool retValue = false;
        if (location < 0 || location > dice.Count)
            retValue = false;
        else
        {
            int Size = dice.Count;
            dice.RemoveAt(location);
            if (this.Size < Size) retValue = true;
        }

        return retValue;
    }

    

    public int this[int index]
    {
        get => this.dice[index];
        set => this.dice[index] = value;
    }
}


