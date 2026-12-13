using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StatisticsView
{
    private static readonly Color ButtonColor = new Color32(172, 212, 204, 255);
    private static readonly Color DisabledColor = new Color32(223, 224, 213, 255);
    private readonly GameObject overlay;
    private StatisticsData statistics;
    private int currentSessionIndex;

    private readonly TMP_Text dateText;
    private readonly TMP_Text winnerText;
    private readonly TMP_Text playersText;
    private readonly TMP_Text pageText;

    private readonly Button previousButton;
    private readonly Button nextButton;


    public StatisticsView(BoardUI ui, RectTransform parent)
    {
        Color ink = new Color32(21, 47, 57, 255);
        Image background = ui.Panel(parent, "Statistics overlay", 0, 0, 1600, 900, new Color32(0, 0, 0, 180));

        background.raycastTarget = true;

        overlay = background.gameObject;

        Image window = ui.Panel(overlay.transform, "Statistics window", 350, 150, 900, 600, new Color32(255, 249, 229, 255));

        ui.Text(window.transform, "Статистика", 100, 20, 700, 70, 42, ink, true);

        Image closeFace = ui.Panel(window.transform, "Close button", 825, 20, 55, 55, new Color32(190, 65, 65, 255));

        BoardUI.Clickable(closeFace, Hide);

        ui.Text(closeFace.transform, "X", 0, 0, 55, 55, 30, Color.white);

        dateText = ui.Text(window.transform, "", 50, 100, 800, 45, 26, ink);
        winnerText = ui.Text(window.transform, "", 50, 150, 800, 50, 32, ink, true);
        playersText = ui.Text(window.transform, "", 80, 215, 740, 250, 25, ink, false, TextAlignmentOptions.Left);
        pageText = ui.Text(window.transform, "", 300, 500, 300, 60, 26, ink, true);

        Image previousFace = ui.Panel(window.transform, "Previous button", 100, 500, 160, 60, ButtonColor);
        previousButton = BoardUI.Clickable(previousFace, ShowPreviousSession);
        ui.Text(previousFace.transform, "Назад", 0, 0, 160, 60, 25, ink, true);

        Image nextFace = ui.Panel(window.transform, "Next button", 640, 500, 160, 60, ButtonColor);
        nextButton = BoardUI.Clickable(nextFace, ShowNextSession);
        ui.Text(nextFace.transform, "Далее", 0, 0, 160, 60, 25, ink, true);

        Hide();
    }

    public void Show()
    {
        overlay.SetActive(true);
        try
        {
            statistics = StatisticsManager.LoadStatistics();
        }
        catch (System.Exception error) when (error is System.IO.IOException || error is System.UnauthorizedAccessException || error is System.ArgumentException)
        {
            Debug.LogException(error);
            statistics = null;
        }

        if (statistics?.Sessions == null)
        {
            ShowMessage("Не удалось прочитать историю партий");
            return;
        }
        if (statistics.Sessions.Count == 0)
        {
            ShowMessage("Нет сыгранных партий");
            return;
        }

        // При открытии показываем последнюю завершённую партию.
        currentSessionIndex = statistics.Sessions.Count - 1;
        RefreshStatistics();
    }

    public void Hide()
    {
        overlay.SetActive(false);
    }

    private void ShowMessage(string message)
    {
        dateText.text = "";
        winnerText.text = message;
        playersText.text = "";
        pageText.text = "";
        UpdateButtons(false, false);
    }

    private void RefreshStatistics()
    {
        SessionData session = statistics.Sessions[currentSessionIndex];
        pageText.text = $"Партия {currentSessionIndex + 1} / {statistics.Sessions.Count}";
        UpdateButtons(currentSessionIndex > 0, currentSessionIndex < statistics.Sessions.Count - 1);

        playersText.text = "";
        if (session?.Players == null || session.Players.Length == 0)
        {
            dateText.text = "";
            winnerText.text = "Нет данных об игроках";
            return;
        }

        dateText.text = session.Date;
        winnerText.text = $"Победитель — {session.Winner}";
        foreach (PlayerData player in session.Players)
        {
            if (player == null) continue;
            if (playersText.text.Length > 0) playersText.text += "\n\n";
            playersText.text += $"<b>{player.Name}</b>\n";
            playersText.text += $"Заработано: {player.TotalEarned} мон.      Остаток: {player.Coins} мон.\n";
            playersText.text += $"Построено достопримечательностей: {player.BuiltLandmarksCount}";
        }
    }

    private void UpdateButtons(bool canGoBack, bool canGoNext)
    {
        previousButton.interactable = canGoBack;
        nextButton.interactable = canGoNext;
        previousButton.image.color = canGoBack ? ButtonColor : DisabledColor;
        nextButton.image.color = canGoNext ? ButtonColor : DisabledColor;
    }

    private void ShowPreviousSession()
    {
        if (currentSessionIndex <= 0) return;
        currentSessionIndex--;
        RefreshStatistics();
    }

    private void ShowNextSession()
    {
        if (currentSessionIndex >= statistics.Sessions.Count - 1) return;
        currentSessionIndex++;
        RefreshStatistics();
    }
}
