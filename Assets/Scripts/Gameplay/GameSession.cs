using System.Collections.Generic;
using System;

public class GameSession
{
    private readonly Dictionary<LandmarkType, LandmarkDefinition> landmarks = new();
    public IReadOnlyCollection<LandmarkDefinition> Landmarks => landmarks.Values;
    private Player[] players;
    private Market market;
    private EstablishmentCatalog catalog;
    private int currentPlayerIndex;
    private Dice dice = new Dice();
    public TurnPhase Phase { get; private set; } = TurnPhase.AwaitingRoll;
    public int LastRoll { get; private set; } = 0;
    public event Action GameEnded;

    public GameSession(Player[] participants, Market market, EstablishmentCatalog catalog,
        IEnumerable<LandmarkDefinition> landmarks)
    {
        players = participants;
        currentPlayerIndex = 0;
        this.market = market;
        this.catalog = catalog;

        foreach (LandmarkDefinition landmark in landmarks)
        {
            if (landmark == null || !landmark.Included || landmark.Cost <= 0
                || string.IsNullOrWhiteSpace(landmark.Name) || this.landmarks.ContainsKey(landmark.Type))
            {
                continue;
            }
            // Состав и цены фиксируются в момент начала партии.
            this.landmarks.Add(landmark.Type, new LandmarkDefinition(landmark.Type, landmark.Name, landmark.Cost));
        }
    }

    public Player CurrentPlayer
    {
        get { return players[currentPlayerIndex]; }
    }

    public IReadOnlyList<Player> Players
    {
        get { return players; }
    }

    private void AdvanceToNextPlayer()
    {
        if (currentPlayerIndex + 1 < players.Length)
        {
            currentPlayerIndex++;
        }
        else
        {
            currentPlayerIndex = 0;
        }
    }

    public bool TryEndTurn()
    {
        if (Phase == TurnPhase.AwaitingPurchase || Phase == TurnPhase.AwaitingEndTurn)
        {
            Phase = TurnPhase.AwaitingRoll;
            LastRoll = 0;
            rollIncome.Clear();
            AdvanceToNextPlayer();
            return true;
        }
        return false;
    }

    public bool TryRollDice()
    {
        if (Phase == TurnPhase.AwaitingRoll)
        {
            LastRoll = dice.Roll();
            ResolveIncome();
            Phase = TurnPhase.AwaitingPurchase;
            return true;
        }
        return false;
    }

    public int GetMarketCount(EstablishmentType type)
    {
        return market.GetCount(type);
    }

    private readonly Dictionary<(Player, EstablishmentType), int> rollIncome = new();

    public int GetRollIncome(Player owner, EstablishmentType type)
    {
        rollIncome.TryGetValue((owner, type), out int amount);
        return amount;
    }

    private void ResolveIncome()
    {
        foreach (Player owner in players)
        {
            foreach (Establishment establishment in owner.Establishments)
            {
                bool canEarn = establishment.Color == EstablishmentColor.Blue
                    || (establishment.Color == EstablishmentColor.Green && owner == CurrentPlayer);
                if (!canEarn || !establishment.MatchesRoll(LastRoll))
                    continue;

                owner.AddCoins(establishment.Income);
                rollIncome[(owner, establishment.Type)] =
                    GetRollIncome(owner, establishment.Type) + establishment.Income;
            }
        }
    }

    public bool CanBuyEstablishment(EstablishmentType type)
    {
        return Phase == TurnPhase.AwaitingPurchase && market.GetCount(type) > 0
            && CurrentPlayer.Coins >= catalog.Get(type).Cost;
    }

    public bool TryBuyEstablishment(EstablishmentType type)
    {
        if (!CanBuyEstablishment(type))
        {
            return false;
        }
        Establishment card = catalog.Get(type);
        if (CurrentPlayer.TrySpendCoins(card.Cost))
        {
            market.TryTakeOne(type);
            CurrentPlayer.AddEstablishment(card);
            Phase = TurnPhase.AwaitingEndTurn;
            return true;
        }
        return false;
    }

    public int GetLandmarkCost(LandmarkType type)
    {
        if (!landmarks.TryGetValue(type, out LandmarkDefinition landmark))
        {
            throw new System.ArgumentOutOfRangeException(nameof(type));
        }
        return landmark.Cost;
    }

    public bool CanBuildLandmark(LandmarkType type)
    {
        return Phase == TurnPhase.AwaitingPurchase
            && landmarks.TryGetValue(type, out LandmarkDefinition landmark)
            && CurrentPlayer.Coins >= landmark.Cost
            && !CurrentPlayer.HasBuiltLandmark(type);
    }

    public bool TryBuildLandmark(LandmarkType type)
    {
        if (!CanBuildLandmark(type))
        {
            return false;
        }
        if (CurrentPlayer.TrySpendCoins(GetLandmarkCost(type)))
        {
            CurrentPlayer.TryAddLandmark(type);
            if (HasBuiltAllLandmarks())
            {
                Phase = TurnPhase.GameOver;
                GameEnded?.Invoke();
            }
            else
            {
                Phase = TurnPhase.AwaitingEndTurn;
            }
            return true;
        }
        return false;
    }

    private bool HasBuiltAllLandmarks()
    {
        foreach (LandmarkType type in landmarks.Keys)
        {
            if (!CurrentPlayer.HasBuiltLandmark(type))
            {
                return false;
            }
        }
        return true;
    }

}
