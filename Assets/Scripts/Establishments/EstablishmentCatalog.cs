using System.Collections.Generic;

public class EstablishmentCatalog
{
    private readonly Dictionary<EstablishmentType, Establishment> definitions = new();
    private readonly Dictionary<EstablishmentType, int> initialStock = new();
    private readonly List<Establishment> offers = new();
    public IReadOnlyList<Establishment> Offers => offers;

    public EstablishmentCatalog(IEnumerable<EstablishmentDefinition> settings)
    {
        foreach (EstablishmentDefinition item in settings)
        {
            if (item == null || !item.Included || item.Stock <= 0 || definitions.ContainsKey(item.Type))
            {
                continue;
            }

            // Пока реализованы только синие и зелёные карты.
            if (item.Color != EstablishmentColor.Blue && item.Color != EstablishmentColor.Green)
            {
                continue;
            }

            if (item.ActivationNumbers == null || item.ActivationNumbers.Length == 0)
            {
                continue;
            }

            Establishment card = CreateCard(item);
            definitions.Add(item.Type, card);
            initialStock.Add(item.Type, item.Stock);
            offers.Add(card);
        }

        // Стартовые карты выдаются даже при отключении их продажи.
        foreach (EstablishmentDefinition item in EstablishmentDefinition.CreateDefaults())
        {
            if ((item.Type == EstablishmentType.WheatField || item.Type == EstablishmentType.Bakery)
                && !definitions.ContainsKey(item.Type))
            {
                definitions.Add(item.Type, CreateCard(item));
            }
        }
    }

    private static Establishment CreateCard(EstablishmentDefinition item)
    {
        return new Establishment(item.Type, item.Name, item.Color, item.Cost, item.Income, item.ActivationNumbers);
    }

    public Market CreateMarket()
    {
        Market market = new Market();
        foreach (var entry in initialStock)
        {
            market.AddCard(entry.Key, entry.Value);
        }
        return market;
    }

    public Establishment Get(EstablishmentType type)
    {
        return definitions[type];
    }
}
