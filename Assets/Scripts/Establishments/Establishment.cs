public class Establishment
{
    public EstablishmentType Type { get; }
    public string Name { get; }
    public EstablishmentColor Color { get; }
    public int Cost { get; }
    public int Income { get; }
    private readonly int[] activationNumbers;
    public string ActivationText => string.Join(", ", activationNumbers);

    public Establishment(
        EstablishmentType type,
        string name,
        EstablishmentColor color,
        int cost,
        int income,
        int[] activationNumbers)
    {
        Type = type;
        Name = name;
        Color = color;
        Cost = cost;
        Income = income;
        this.activationNumbers = (int[])activationNumbers.Clone();
    }

    public bool MatchesRoll(int roll)
    {
        foreach (int number in activationNumbers)
        {
            if (number == roll)
            {
                return true;
            }
        }
        return false;
    }
}
