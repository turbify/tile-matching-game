using System;
using System.Collections.Generic;

public interface IGameEvents
{
    // Tile / board events

    event Action<TileData>       OnTileSentToTray;

    event Action<TrayState>      OnTrayChanged;

    event Action<List<TileData>> OnTrayMatch;

    event Action                 OnTrayFull;

    event Action<int>            OnLayerCleared;   // layer index just cleared
    event Action                 OnBoardCleared;   // all board tiles gone + tray empty
    event Action                 OnNoMovesLeft;
    event Action                 OnGameReset;

    // Raise methods

    void RaiseTileSentToTray(TileData tile);
    void RaiseTrayChanged(TrayState tray);
    void RaiseTrayMatch(List<TileData> tiles);
    void RaiseTrayFull();
    void RaiseLayerCleared(int layer);
    void RaiseBoardCleared();
    void RaiseNoMovesLeft();
    void RaiseGameReset();
}
