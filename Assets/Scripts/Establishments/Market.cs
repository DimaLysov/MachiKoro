using System.Collections.Generic;

public class Market
{
    private Dictionary<EstablishmentType, int> stock = new Dictionary<EstablishmentType, int>();

    public void AddCard(EstablishmentType typeCard, int count)
    {
        if (count <= 0)
        {
            return;
        }
        if (stock.ContainsKey(typeCard)) 
        {
            this.stock[typeCard] += count;
        } else
        {
            this.stock.Add(typeCard, count);
        }
    }

    public int GetCount(EstablishmentType type)
    {
        if (stock.ContainsKey(type))
        {
            return this.stock[type];
        }
        return 0;
    }

    public bool TryTakeOne(EstablishmentType type)
    {
        if (this.GetCount(type) >= 1)
        {
            this.stock[type] -= 1;
            return true;
        }
        return false;
    }

}