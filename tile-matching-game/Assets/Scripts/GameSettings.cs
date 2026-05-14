using UnityEngine;


[CreateAssetMenu(fileName = "GameSettings", menuName = "Mahjong/GameSettings")]
public class GameSettings : ScriptableObject
{
    [Header("Tile Icons")]
    [Tooltip("Assign sprites here. Each sprite will be paired (x2). Count must be even.")]
    [SerializeField] private Sprite[] _tileIcons;

    [Header("Board Layout")]
    [SerializeField, Range(2, 4)] private int _layerCount = 3;
    [SerializeField, Range(7, 9)] private int _boardColumns = 8;
    [SerializeField, Range(5, 9)] private int _boardRows = 6;

    [Header("Visuals")]
    [SerializeField] private float _tileWidth = 1.1f;
    [SerializeField] private float _tileHeight = 1.4f;
    [SerializeField] private float _layerOffset = 0.1f;  // visual Z offset per layer
    [SerializeField] private float _layerYOffset = 0.05f; // subtle Y shift per layer

    [Header("Gameplay")]
    [SerializeField, Range(0f, 2f)] private float _matchDelay = 0.3f;

    // Public read-only accessors
    public Sprite[] TileIcons     => _tileIcons;
    public int      LayerCount    => _layerCount;
    public int      BoardColumns  => _boardColumns;
    public int      BoardRows     => _boardRows;
    public float    TileWidth     => _tileWidth;
    public float    TileHeight    => _tileHeight;
    public float    LayerOffset   => _layerOffset;
    public float    LayerYOffset  => _layerYOffset;
    public float    MatchDelay    => _matchDelay;

    public int ValidIconCount
    {
        get
        {
            if (_tileIcons == null) return 0;
            int count = 0;
            foreach (var s in _tileIcons) if (s != null) count++;
            return count % 2 == 0 ? count : count - 1;
        }
    }
}
