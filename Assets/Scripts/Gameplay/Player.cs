using System.Collections.Generic;

public class Player
{
    private List<Establishment> establishments = new List<Establishment>();
    private readonly HashSet<LandmarkType> builtLandmarks = new HashSet<LandmarkType>();

    public string Name { get; private set; }
    public int Coins { get; private set; }
    public int TotalEarned { get; private set; }

    public Player(string name, int startingCoins)
    {
        this.Name = name;
        this.Coins = startingCoins;
    }

    public bool HasBuiltLandmark(LandmarkType type)
    {
        return this.builtLandmarks.Contains(type);
    }

    public bool TryAddLandmark(LandmarkType type)
    {
        return this.builtLandmarks.Add(type);
    }

    public int BuiltLandmarksCount
    {
        get { return this.builtLandmarks.Count; }
    }

    public IReadOnlyList<Establishment> Establishments
    {
        get { return this.establishments; }
    }

    public int CountEstablishments(EstablishmentType type)
    {
        int count = 0;
        foreach (Establishment card in this.establishments)
        {
            if (card.Type == type)
            {
                count++;
            }
        }
        return count;
    }

    public void AddEstablishment(Establishment establishment)
    {
        this.establishments.Add(establishment);
    }

    public void AddCoins(int amount)
    {
        if (amount > 0)
        {
            this.Coins += amount;
            this.TotalEarned += amount;
        }
    }

    public bool TrySpendCoins(int amount)
    {
        if (amount > 0 && amount <= this.Coins)
        {
            this.Coins -= amount;
            return true;
        }
        else
        {
            return false;
        }
    }
}
