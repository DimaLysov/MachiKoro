[System.Serializable]
public class LandmarkDefinition
{
    public LandmarkType Type;
    public string Name;
    public int Cost;
    public bool Included = true;

    public LandmarkDefinition(LandmarkType type, string name, int cost)
    {
        Type = type;
        Name = name;
        Cost = cost;
    }

    public static LandmarkDefinition[] CreateDefaults()
    {
        return new LandmarkDefinition[]
        {
            new(LandmarkType.TrainStation, "Вокзал", 4),
            new(LandmarkType.ShoppingMall, "Торговый центр", 10),
            new(LandmarkType.AmusementPark, "Парк развлечений", 16),
            new(LandmarkType.RadioTower, "Радиовышка", 22)
        };
    }
}
