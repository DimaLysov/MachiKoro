[System.Serializable]
public class EstablishmentDefinition
{
    public EstablishmentType Type;
    public string Name;
    public EstablishmentColor Color;
    public int Cost;
    public int Income;
    public int[] ActivationNumbers;
    public int Stock = 6;
    public bool Included = true;

    public EstablishmentDefinition(EstablishmentType type, string name, EstablishmentColor color,
        int cost, int income, params int[] activationNumbers)
    {
        Type = type;
        Name = name;
        Color = color;
        Cost = cost;
        Income = income;
        ActivationNumbers = activationNumbers;
    }

    public static EstablishmentDefinition[] CreateDefaults()
    {
        return new EstablishmentDefinition[]
        {
            new(EstablishmentType.WheatField, "Пшеничное поле", EstablishmentColor.Blue, 1, 1, 1),
            new(EstablishmentType.Farm, "Ферма", EstablishmentColor.Blue, 1, 1, 2),
            new(EstablishmentType.Bakery, "Пекарня", EstablishmentColor.Green, 1, 1, 2, 3),
            new(EstablishmentType.ConvenienceStore, "Магазин", EstablishmentColor.Green, 2, 3, 4),
            new(EstablishmentType.Forest, "Лес", EstablishmentColor.Blue, 3, 1, 5),
            new(EstablishmentType.Apiary, "Пасека", EstablishmentColor.Blue, 2, 1, 3) { Stock = 2, Included = false },
            new(EstablishmentType.Workshop, "Мастерская", EstablishmentColor.Green, 2, 3, 4) { Stock = 2, Included = false },
            new(EstablishmentType.Orchard, "Сад", EstablishmentColor.Blue, 3, 2, 5) { Stock = 2, Included = false },
            new(EstablishmentType.FlowerShop, "Цветочная лавка", EstablishmentColor.Green, 3, 4, 6) { Stock = 2, Included = false }
        };
    }
}
