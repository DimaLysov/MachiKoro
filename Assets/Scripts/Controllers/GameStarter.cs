using TMPro;
using UnityEngine;

public class GameStarter : MonoBehaviour
{
    [SerializeField] private int startCoins = 3;
    [SerializeField] private RectTransform canvas;
    [SerializeField] private TMP_FontAsset font;
    [Tooltip("Included включает продажу. Stock задаёт запас на начало каждой партии.")]
    [SerializeField] private EstablishmentDefinition[] establishments = EstablishmentDefinition.CreateDefaults();
    [Tooltip("Перед запуском отметьте Included у достопримечательностей этой партии.")]
    [SerializeField] private LandmarkDefinition[] landmarks = LandmarkDefinition.CreateDefaults();

    private EstablishmentCatalog catalog;
    private GameSession session;
    private GameBoardView board;
    private Player firstPlayer;
    private Player secondPlayer;

    private void Start()
    {
        if (canvas == null)
        {
            Canvas sceneCanvas = FindFirstObjectByType<Canvas>();
            if (sceneCanvas == null)
            {
                Debug.LogError("Для отображения игрового поля нужен активный Canvas.", this);
                return;
            }

            canvas = sceneCanvas.GetComponent<RectTransform>();
        }

        catalog = new EstablishmentCatalog(establishments);
        CreateSession();
        board = new GameBoardView(canvas, font, catalog, session.Landmarks,
            BuyEstablishment, BuildLandmark, OnActionClicked, OnStatisticsClicked);
        RefreshUI();
    }

    private void CreateSession()
    {
        firstPlayer = new Player("Дима", startCoins);
        secondPlayer = new Player("Рома", startCoins);
        Player[] players = { firstPlayer, secondPlayer };

        foreach (Player player in players)
        {
            player.AddEstablishment(catalog.Get(EstablishmentType.WheatField));
            player.AddEstablishment(catalog.Get(EstablishmentType.Bakery));
        }

        // Для повторной партии сохраняем настройку городов и восстанавливаем рынок.
        var selected = session == null ? landmarks : session.Landmarks;
        session = new GameSession(players, catalog.CreateMarket(), catalog, selected);
        session.GameEnded += OnGameEnded;
    }

    private void OnActionClicked()
    {
        switch (session.Phase)
        {
            case TurnPhase.AwaitingRoll:
                session.TryRollDice();
                break;
            case TurnPhase.GameOver:
                CreateSession();
                break;
            default:
                session.TryEndTurn();
                break;
        }
        RefreshUI();
    }

    private void BuyEstablishment(Establishment card)
    {
        if (session.TryBuyEstablishment(card.Type))
        {
            Debug.Log($"{session.CurrentPlayer.Name} купил карту «{card.Name}».");
            RefreshUI();
        }
    }

    private void BuildLandmark(LandmarkDefinition landmark)
    {
        if (session.TryBuildLandmark(landmark.Type))
        {
            Debug.Log($"{session.CurrentPlayer.Name} построил объект «{landmark.Name}».");
            RefreshUI();
        }
    }

    private void RefreshUI()
    {
        board.Refresh(session, firstPlayer, secondPlayer);
    }

    private void OnDestroy()
    {
        board?.Dispose();
    }

    private void OnGameEnded()
    {
        SessionData data = SessionData.FromSession(session);

        StatisticsManager.SaveSession(data);

        Debug.Log("Статистика партии сохранена.");
    }

    private void OnStatisticsClicked()
    {
        board.ShowStatistics();
    }
}
