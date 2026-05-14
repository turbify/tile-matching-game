using UnityEngine;
using UnityEngine.UI;


public class GameInstaller : MonoBehaviour
{
    // Inspector references

    [Header("Data")]
    [SerializeField] private GameSettings _settings;

    [Header("Scene Objects")]
    [SerializeField] private BoardView _boardView;
    [SerializeField] private TrayView _trayView;

    [Header("UI (optional)")]
    [SerializeField] private Button _resetButton;
    [SerializeField] private GameObject _winPanel;
    [SerializeField] private GameObject _noMovesPanel;

    // Private runtime objects

    private GameEventBus _eventBus;
    private BoardState _boardState;
    private MahjongSelectionRule _selectionRule;
    private SolvableLayoutGenerator _layoutGenerator;
    private GameController _gameController;

    // Unity lifecycle

    private void Awake()
    {
        _eventBus = new GameEventBus();
        _boardState = new BoardState();
        _selectionRule = new MahjongSelectionRule();
        _layoutGenerator = new SolvableLayoutGenerator(_selectionRule);
        _gameController = new GameController(_boardState, _selectionRule, _eventBus, _settings);

        // Board view subscribes internally, just needs init
        _boardView.Initialise(_settings, _eventBus, this);

        // TrayView subscribes to OnTrayChanged / OnTrayMatch internally
        if (_trayView != null)
            _trayView.Initialise(_eventBus);

        // GameInstaller-level subscriptions
        _eventBus.OnTileSentToTray += HandleTileSentToTray;
        _eventBus.OnTrayFull += HandleNoMovesLeft;
        _eventBus.OnBoardCleared += HandleBoardCleared;
        _eventBus.OnNoMovesLeft += HandleNoMovesLeft;
        _eventBus.OnGameReset += HandleGameReset;

        if (_resetButton != null)
            _resetButton.onClick.AddListener(ResetGame);

        SetPanelActive(_winPanel, false);
        SetPanelActive(_noMovesPanel, false);
    }

    private void Start() => StartNewGame();

    private void OnDestroy()
    {
        _eventBus.OnTileSentToTray -= HandleTileSentToTray;
        _eventBus.OnTrayFull -= HandleNoMovesLeft;
        _eventBus.OnBoardCleared -= HandleBoardCleared;
        _eventBus.OnNoMovesLeft -= HandleNoMovesLeft;
        _eventBus.OnGameReset -= HandleGameReset;
    }

    // Public API used by TileView

    public void OnTileViewTapped(int col, int row, int layer)
    {
        _gameController.OnTileTapped(col, row, layer);
    }

    // Game lifecycle

    private void StartNewGame()
    {
        SetPanelActive(_winPanel, false);
        SetPanelActive(_noMovesPanel, false);

        _gameController.ResetTray();

        _layoutGenerator.Generate(_boardState, _settings);
        _boardView.RebuildBoard(_boardState);
        _boardView.RefreshSelectableVisuals(_gameController);
    }

    public void ResetGame()
    {
        _eventBus.RaiseGameReset();
        StartNewGame();
    }

    // Event handlers

    private void HandleTileSentToTray(TileData _) =>
        _boardView.RefreshSelectableVisuals(_gameController);

    private void HandleBoardCleared() => SetPanelActive(_winPanel, true);
    private void HandleNoMovesLeft() => SetPanelActive(_noMovesPanel, true);
    private void HandleGameReset() { /* handled in StartNewGame */ }

    private static void SetPanelActive(GameObject panel, bool active)
    {
        if (panel != null) panel.SetActive(active);
    }
}