using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameBoardView
{
    private static readonly Color Ink = new Color32(21, 47, 57, 255);
    private static readonly Color Paper = new Color32(255, 249, 229, 255);
    private static readonly Color Gold = new Color32(255, 198, 71, 255);
    private static readonly Color Mint = new Color32(172, 212, 204, 255);
    private static readonly Color Blue = new Color32(37, 105, 166, 255);
    private static readonly Color Green = new Color32(27, 119, 89, 255);
    private static readonly Color Slate = new Color32(31, 72, 81, 255);

    private readonly BoardUI ui;
    private readonly RectTransform root;
    private readonly List<Establishment> cityCards;
    private readonly IReadOnlyCollection<LandmarkDefinition> landmarks;
    private readonly Dictionary<Establishment, (Button button, TMP_Text stock)> market = new();
    private readonly Dictionary<LandmarkDefinition, (Button button, TMP_Text status)> goals = new();
    private readonly PlayerTable top;
    private readonly PlayerTable bottom;
    private readonly TMP_Text turn;
    private readonly TMP_Text instruction;
    private readonly TMP_Text actionLabel;
    private readonly TMP_Text unrolled;
    private readonly Button statisticsButton;
    private readonly StatisticsView statisticsView;
    private readonly Image[] pips = new Image[9];

    public GameBoardView(RectTransform canvas,
                         TMP_FontAsset font,
                         EstablishmentCatalog catalog,
                         IReadOnlyCollection<LandmarkDefinition> landmarks, 
                         Action<Establishment> buy,
                         Action<LandmarkDefinition> build, 
                         UnityEngine.Events.UnityAction action,
                         UnityEngine.Events.UnityAction showStatistics)
    {
        ui = new BoardUI(font);
        this.landmarks = landmarks;
        cityCards = new List<Establishment>(catalog.Offers);
        foreach (var type in new[] { EstablishmentType.WheatField, EstablishmentType.Bakery })
        {
            if (!cityCards.Contains(catalog.Get(type)))
                cityCards.Add(catalog.Get(type));
        }

        Image background = ui.Panel(canvas, "Tabletop", 0, 0, 0, 0, new Color32(12, 44, 52, 255));
        background.rectTransform.anchorMin = Vector2.zero;
        background.rectTransform.anchorMax = Vector2.one;
        root = BoardUI.Box(canvas, "Game board", 0, 0, 1600, 900);
        root.anchorMin = root.anchorMax = root.pivot = new Vector2(0.5f, 0.5f);

        top = CreateTable(18);
        bottom = CreateTable(712);
        CreateMarket(catalog.Offers, buy);
        CreateGoals(build);

        Transform controls = ui.Panel(root, "Turn", 1196, 215, 370, 466, Slate).transform;
        turn = ui.Text(controls, "", 12, 22, 346, 55, 33, Paper, true);
        Transform die = ui.Panel(controls, "Die", 111, 98, 148, 148, Paper).transform;
        unrolled = ui.Text(die, "?", 0, 0, 148, 148, 96, Ink, true);
        for (int i = 0; i < pips.Length; i++)
            pips[i] = ui.Panel(die, "Pip", 22 + i % 3 * 40, 22 + i / 3 * 40, 24, 24, Ink);

        instruction = ui.Text(controls, "", 10, 264, 350, 78, 23, Paper);
        Image face = ui.Panel(controls, "Turn action", 22, 360, 326, 80, Gold);
        BoardUI.Clickable(face, action);
        actionLabel = ui.Text(face.transform, "", 8, 0, 310, 80, 29, Ink, true);

        Image statisticsFace = ui.Panel(controls, "Statistics button", 22, 264, 326, 80, Mint);
        statisticsButton = BoardUI.Clickable(statisticsFace, showStatistics);
        ui.Text(statisticsFace.transform, "Статистика", 8, 0, 310, 80, 29, Ink, true);
        statisticsView = new StatisticsView(ui, root);
    }


    private void CreateMarket(IReadOnlyList<Establishment> cards, Action<Establishment> buy)
    {
        ui.Text(root, "Рынок", 34, 202, 260, 46, 31, Paper, true, TextAlignmentOptions.Left);
        ui.Text(root, "Синие — в любой ход     •     Зелёные — в свой ход", 414, 204, 754, 44,
            21, Mint, false, TextAlignmentOptions.Right);
        float step = Mathf.Min(230, 1146f / Mathf.Max(1, cards.Count));
        foreach (Establishment card in cards)
        {
            float w = step - 12;
            Color color = card.Color == EstablishmentColor.Blue ? Blue : Green;
            Image face = ui.Panel(root, card.Name, 34 + market.Count * step, 259, w, 249, Paper);
            Transform body = face.transform;
            Button button = BoardUI.Clickable(face, () => buy(card));
            var header = ui.Panel(body, "Header", 5, 5, w - 10, 43, color);
            float badge = Mathf.Min(52, w * 0.30f);
            var roll = ui.Panel(header.transform, "Roll", 5, 4, badge, 35, Paper);
            ui.Text(roll.transform, card.ActivationText, 2, 0, badge - 4, 35, 23, color, true);
            ui.Text(header.transform, card.Name, badge + 9, 0, w - badge - 24, 43, 22, Color.white, true);
            ui.Panel(body, "Paper", 5, 49, w - 10, 138, Paper);
            ui.Picture(body, 5, 49, w - 10, 138, card.Type.ToString());
            var footer = ui.Panel(body, "Effect", 5, 188, w - 10, 56, color);
            float coinSize = Mathf.Min(44, w * 0.30f);
            var coin = ui.Panel(footer.transform, "Cost", 6, (56 - coinSize) / 2, coinSize, coinSize, Gold);
            ui.Text(coin.transform, card.Cost.ToString(), 0, 0, coinSize, coinSize, 25, Ink, true);
            float textWidth = w - coinSize - 24;
            ui.Text(footer.transform, $"Доход +{card.Income}", coinSize + 9, 1, textWidth, 29, 21, Color.white, true);
            TMP_Text stock = ui.Text(footer.transform, "", coinSize + 9, 28, textWidth, 25, 17, Paper);
            market.Add(card, (button, stock));
        }
    }

    private void CreateGoals(Action<LandmarkDefinition> build)
    {
        ui.Text(root, "Достопримечательности", 34, 521, 720, 48, 30, Paper, true, TextAlignmentOptions.Left);
        float step = Mathf.Min(300, 1146f / Mathf.Max(1, landmarks.Count));
        foreach (LandmarkDefinition goal in landmarks)
        {
            float width = step - 12;
            Image face = ui.Panel(root, goal.Name, 34 + goals.Count * step, 579, width, 102, Paper);
            Button button = BoardUI.Clickable(face, () => build(goal));
            float artSize = Mathf.Min(88, width * 0.34f);
            ui.Picture(face.transform, 7, (102 - artSize) / 2, artSize, artSize, goal.Type.ToString());
            float textWidth = width - artSize - 25;
            ui.Text(face.transform, goal.Name, artSize + 16, 14, textWidth, 36, 21, Ink, true);
            TMP_Text status = ui.Text(face.transform, "", artSize + 16, 49, textWidth, 37, 21, Green, true);
            goals.Add(goal, (button, status));
        }
    }

    private class PlayerTable
    {
        public Image Frame;
        public TMP_Text Name;
        public TMP_Text Balance;
        public TMP_Text Progress;
        public TMP_Text Income;
        public readonly List<(Image frame, RawImage art, TMP_Text count, TMP_Text income)> Cards = new();
        public readonly List<RawImage> Goals = new();
    }

    private PlayerTable CreateTable(int y)
    {
        var table = new PlayerTable();
        table.Frame = ui.Panel(root, "Player table", 34, y, 1532, 170, Gold);
        Transform body = ui.Panel(table.Frame.transform, "City", 4, 4, 1524, 162, Slate).transform;
        table.Name = ui.Text(body, "", 26, 13, 320, 49, 36, Paper, true, TextAlignmentOptions.Left);
        table.Balance = ui.Text(body, "", 26, 62, 320, 40, 28, Gold, true, TextAlignmentOptions.Left);
        table.Income = ui.Text(body, "", 26, 105, 320, 40, 24, Mint, true, TextAlignmentOptions.Left);
        ui.Text(body, "Постройки", 387, 9, 300, 34, 21, Mint, true, TextAlignmentOptions.Left);
        float step = 660f / cityCards.Count;
        foreach (Establishment card in cityCards)
        {
            float x = 387 + table.Cards.Count * step;
            float width = step - 10;
            Image frame = ui.Panel(body, "Card", x, 50, width, 94, Paper);
            var art = ui.Picture(frame.transform, 0, 0, width, 94, card.Type.ToString());
            float badgeWidth = Mathf.Min(38, width / 2);
            var badge = ui.Panel(frame.transform, "Count", width - badgeWidth, 61, badgeWidth, 33, Ink);
            var count = ui.Text(badge.transform, "", 0, 0, badgeWidth, 33, 21, Paper, true);
            var payout = ui.Panel(frame.transform, "Income", 0, 0, badgeWidth, 33, Gold);
            var income = ui.Text(payout.transform, "", 0, 0, badgeWidth, 33, 22, Ink, true);
            table.Cards.Add((frame, art, count, income));
        }

        table.Progress = ui.Text(body, "", 1074, 9, 436, 34, 21, Mint, true, TextAlignmentOptions.Left);
        float gap = Mathf.Min(109, 436f / Mathf.Max(1, landmarks.Count));
        foreach (LandmarkDefinition goal in landmarks)
        {
            var frame = ui.Panel(body, "Goal", 1074 + table.Goals.Count * gap, 50, gap - 10, 94, Mint);
            var art = ui.Picture(frame.transform, 0, 0, gap - 10, 94, goal.Type.ToString());
            table.Goals.Add(art);
        }
        return table;
    }

    private void ShowCity(PlayerTable table, Player player, GameSession session)
    {
        int total = 0;
        table.Frame.color = session.CurrentPlayer == player ? Gold : Slate;
        table.Name.text = player.Name;
        table.Balance.text = $"{player.Coins} мон.";
        for (int i = 0; i < cityCards.Count; i++)
        {
            int amount = player.CountEstablishments(cityCards[i].Type);
            var slot = table.Cards[i];
            int earned = session.GetRollIncome(player, cityCards[i].Type);
            total += earned;
            slot.frame.color = earned > 0 ? Gold : amount > 0 ? Paper : Mint;
            slot.income.transform.parent.gameObject.SetActive(earned > 0);
            slot.income.text = earned > 0 ? $"+{earned}" : "";
            slot.art.color = amount > 0 ? Color.white : new Color(1, 1, 1, 0.18f);
            slot.count.text = amount.ToString();
        }

        table.Income.text = session.LastRoll == 0 ? "" : $"За бросок: +{total} мон.";
        int index = 0;
        int built = 0;
        foreach (LandmarkDefinition goal in landmarks)
        {
            bool owned = player.HasBuiltLandmark(goal.Type);
            if (owned) built++;
            table.Goals[index++].color = owned ? Color.white : new Color(1, 1, 1, 0.18f);
        }
        table.Progress.text = $"Достопримечательности   {built} / {landmarks.Count}";
    }

    public void ShowStatistics()
    {
        statisticsView.Show();
    }

    public void Refresh(GameSession session, Player first, Player second)
    {
        ShowCity(top, second, session);
        ShowCity(bottom, first, session);
        foreach (var entry in market)
        {
            Establishment card = entry.Key;
            int left = session.GetMarketCount(card.Type);
            bool enabled = session.CanBuyEstablishment(card.Type);
            entry.Value.button.interactable = enabled;
            entry.Value.button.image.color = enabled ? Gold : Paper;
            entry.Value.stock.text = left == 0 ? "Раскуплено" : $"Осталось {left}";
        }
        foreach (var entry in goals)
        {
            LandmarkDefinition goal = entry.Key;
            bool enabled = session.CanBuildLandmark(goal.Type);
            entry.Value.button.interactable = enabled;
            entry.Value.button.image.color = enabled ? Gold : Paper;
            entry.Value.status.text = session.CurrentPlayer.HasBuiltLandmark(goal.Type)
                ? "Построено" : $"{goal.Cost} мон.";
        }

        bool won = session.Phase == TurnPhase.GameOver;
        statisticsButton.gameObject.SetActive(won);
        instruction.gameObject.SetActive(!won);
        turn.text = won ? $"Победитель — {session.CurrentPlayer.Name}!" : $"Ход: {session.CurrentPlayer.Name}";
        switch (session.Phase)
        {
            case TurnPhase.AwaitingRoll:
                instruction.text = "Сначала бросок,\nзатем одна покупка";
                actionLabel.text = "Бросить кубик";
                break;
            case TurnPhase.AwaitingPurchase:
                instruction.text = $"Выпало {session.LastRoll}\nВыберите карту или пасуйте";
                actionLabel.text = "Завершить ход";
                break;
            case TurnPhase.AwaitingEndTurn:
                instruction.text = "Покупка совершена";
                actionLabel.text = "Завершить ход";
                break;
            case TurnPhase.GameOver:
                instruction.text = "Город построен!";
                actionLabel.text = "Новая игра";
                break;
        }
        ShowDie(session.LastRoll);
    }

    private void ShowDie(int roll)
    {
        // Ячейки граней пронумерованы слева направо, сверху вниз.
        unrolled.gameObject.SetActive(roll == 0);
        string[] patterns = { "", "4", "08", "048", "0268", "02468", "023568" };
        for (int i = 0; i < pips.Length; i++)
        {
            pips[i].gameObject.SetActive(patterns[roll].Contains(i.ToString()));
        }
    }

    public void Dispose()
    {
        ui.Dispose();
    }
}
