using System.Collections.Generic;
using UnityEngine;

public class GameController
{
    public const int MinMatch = 3;

    private readonly IBoardState        _board;
    private readonly ITileSelectionRule _rule;
    private readonly IGameEvents        _events;
    private readonly GameSettings       _settings;
    private readonly TrayState          _tray;

    public IReadOnlyBoardState       Board => _board;
    public TrayState                 Tray  => _tray;

    public GameController(
        IBoardState        board,
        ITileSelectionRule rule,
        IGameEvents        events,
        GameSettings       settings)
    {
        _board    = board;
        _rule     = rule;
        _events   = events;
        _settings = settings;
        _tray     = new TrayState();
    }

    // Public API

    public void OnTileTapped(int col, int row, int layer)
    {
        if (!_rule.CanSelect(col, row, layer, _board))
            return;

        TileData? tileOpt = GetTileData(col, row, layer);
        if (!tileOpt.HasValue) return;

        var tile = tileOpt.Value;

        // Remove from board immediately
        _board.MarkMatched(col, row, layer);
        _events.RaiseTileSentToTray(tile);

        // Check if the layer just became empty
        int tileLayer = tile.Layer;
        if (!LayerHasTiles(tileLayer))
            _events.RaiseLayerCleared(tileLayer);

        // Add to tray and check for match
        var matched = _tray.AddTile(tile, out bool trayFull);

        if (trayFull)
        {
            _events.RaiseTrayChanged(_tray);
            _events.RaiseTrayFull();
            return;
        }

        if (matched != null)
        {
            _events.RaiseTrayChanged(_tray);
            _events.RaiseTrayMatch(matched);
        }
        else
        {
            _events.RaiseTrayChanged(_tray);
        }

        // Win condition: board cleared AND tray emptied by matches
        if (_board.RemainingTileCount == 0 && _tray.Count == 0)
        {
            _events.RaiseBoardCleared();
            return;
        }

        // Board cleared but tray still has unmatched tiles — not a win yet,
        // but if no further board tiles can come in and tray can't self-match → lose.
        if (_board.RemainingTileCount == 0 && _tray.Count > 0)
        {
            // Tray has tiles but no matches possible (all different icons or count < 3)
            if (!TrayHasPossibleMatch())
                _events.RaiseNoMovesLeft();
            // Otherwise player still needs to clear the tray — handled above; 
            // if board is fully matched and tray just cleared, RaiseBoardCleared fires.
            return;
        }

        // Normal play: check if any moves remain
        if (!HasAnyValidMove())
            _events.RaiseNoMovesLeft();
    }

    public bool IsTileSelectable(int col, int row, int layer) =>
        !_board.IsTileMatched(col, row, layer) && _rule.CanSelect(col, row, layer, _board);

    public void ResetTray() => _tray.Clear();

    // Private helpers

    private bool LayerHasTiles(int layer)
    {
        foreach (var t in _board.AllTiles)
            if (!t.IsMatched && t.Layer == layer)
                return true;
        return false;
    }

    private bool HasAnyValidMove()
    {
        // There is a valid move as long as any selectable tile exists on the board
        // and the tray is not already full.
        if (_tray.IsFull) return false;

        foreach (var t in _board.AllTiles)
        {
            if (t.IsMatched) continue;
            if (_rule.CanSelect(t.Column, t.Row, t.Layer, _board))
                return true;
        }
        return false;
    }

    private bool TrayHasPossibleMatch()
    {
        var freq = new Dictionary<int, int>();
        foreach (var t in _tray.Slots)
        {
            freq.TryGetValue(t.IconIndex, out int c);
            freq[t.IconIndex] = c + 1;
        }
        foreach (var count in freq.Values)
            if (count >= MinMatch) return true;
        return false;
    }

    private TileData? GetTileData(int col, int row, int layer)
    {
        foreach (var t in _board.AllTiles)
            if (!t.IsMatched && t.Column == col && t.Row == row && t.Layer == layer)
                return t;
        return null;
    }
}
