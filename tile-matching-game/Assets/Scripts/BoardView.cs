using System.Collections.Generic;
using UnityEngine;

public class BoardView : MonoBehaviour
{
    // Inspector

    [SerializeField] private GameObject _tilePrefab;

    private GameSettings  _settings;
    private IGameEvents   _events;
    private GameInstaller _installer;

    private readonly Dictionary<(int, int, int), TileView> _views = new();

    // Public setup

    public void Initialise(GameSettings settings, IGameEvents events, GameInstaller installer)
    {
        _settings  = settings;
        _events    = events;
        _installer = installer;
        SubscribeEvents();
    }

    // Board population

    public void RebuildBoard(IReadOnlyBoardState board)
    {
        ClearViews();

        foreach (var tile in board.AllTiles)
        {
            if (tile.IsMatched) continue;

            Vector3 worldPos  = TileWorldPosition(tile.Column, tile.Row, tile.Layer);
            int     sortOrder = tile.Layer * 10;

            GameObject go = Instantiate(_tilePrefab, worldPos, Quaternion.identity, transform);
            go.name = $"Tile_{tile.Column}_{tile.Row}_{tile.Layer}";

            foreach (var sr in go.GetComponentsInChildren<SpriteRenderer>())
                sr.sortingOrder = sortOrder + sr.sortingOrder;

            TileView view = go.GetComponent<TileView>();
            Sprite   icon = _settings.TileIcons[tile.IconIndex];
            view.Initialise(tile.Column, tile.Row, tile.Layer, icon, _installer);

            _views[tile.Key] = view;
        }
    }

    // Selectable visual refresh

    public void RefreshSelectableVisuals(GameController controller)
    {
        if (controller == null) return;

        foreach (var kvp in _views)
        {
            if (kvp.Value == null || !kvp.Value.gameObject.activeSelf) continue;
            var (col, row, layer) = kvp.Key;
            bool selectable = controller.IsTileSelectable(col, row, layer);
            kvp.Value.SetBlocked(!selectable);
        }
    }

    // Event handlers

    private void SubscribeEvents()
    {
        _events.OnTileSentToTray += HandleTileSentToTray;
    }

    private void UnsubscribeEvents()
    {
        if (_events == null) return;
        _events.OnTileSentToTray -= HandleTileSentToTray;
    }

    private void HandleTileSentToTray(TileData tile)
    {
        if (_views.TryGetValue(tile.Key, out var view))
            view.PlayMatchedAndHide();
    }

    // Helpers

    private Vector3 TileWorldPosition(int col, int row, int layer)
    {
        float x = col * _settings.TileWidth  + layer * _settings.LayerOffset;
        float y = row * _settings.TileHeight + layer * _settings.LayerYOffset;
        float z = -layer * 0.1f;
        return new Vector3(x, y, z);
    }

    private void ClearViews()
    {
        foreach (var kvp in _views)
            if (kvp.Value != null)
                Destroy(kvp.Value.gameObject);
        _views.Clear();
    }

    private void OnDestroy() => UnsubscribeEvents();
}
