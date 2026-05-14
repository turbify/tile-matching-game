using System;
using System.Collections.Generic;

public class GameEventBus : IGameEvents
{
    public event Action<TileData>       OnTileSentToTray;
    public event Action<TrayState>      OnTrayChanged;
    public event Action<List<TileData>> OnTrayMatch;
    public event Action                 OnTrayFull;
    public event Action<int>            OnLayerCleared;
    public event Action                 OnBoardCleared;
    public event Action                 OnNoMovesLeft;
    public event Action                 OnGameReset;

    public void RaiseTileSentToTray(TileData tile)       => OnTileSentToTray?.Invoke(tile);
    public void RaiseTrayChanged(TrayState tray)         => OnTrayChanged?.Invoke(tray);
    public void RaiseTrayMatch(List<TileData> tiles)     => OnTrayMatch?.Invoke(tiles);
    public void RaiseTrayFull()                          => OnTrayFull?.Invoke();
    public void RaiseLayerCleared(int layer)             => OnLayerCleared?.Invoke(layer);
    public void RaiseBoardCleared()                      => OnBoardCleared?.Invoke();
    public void RaiseNoMovesLeft()                       => OnNoMovesLeft?.Invoke();
    public void RaiseGameReset()                         => OnGameReset?.Invoke();
}
