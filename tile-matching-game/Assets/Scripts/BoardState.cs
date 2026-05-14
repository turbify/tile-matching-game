using System.Collections.Generic;

public class BoardState : IBoardState
{
    private readonly List<TileData> _tiles = new();
    private readonly Dictionary<(int, int, int), int> _indexMap = new(); // key -> list index

    // IReadOnlyBoardState

    public IReadOnlyList<TileData> AllTiles        => _tiles;
    public int                    RemainingTileCount => CountRemaining();

    public bool TileExists(int col, int row, int layer)
    {
        if (!_indexMap.TryGetValue((col, row, layer), out int i)) return false;
        return !_tiles[i].IsMatched;
    }

    public bool IsTileMatched(int col, int row, int layer)
    {
        if (!_indexMap.TryGetValue((col, row, layer), out int i)) return false;
        return _tiles[i].IsMatched;
    }

    public int GetIconIndex(int col, int row, int layer)
    {
        if (!_indexMap.TryGetValue((col, row, layer), out int i)) return -1;
        return _tiles[i].IconIndex;
    }

    // IBoardState

    public void AddTile(TileData tile)
    {
        _indexMap[tile.Key] = _tiles.Count;
        _tiles.Add(tile);
    }

    public void MarkMatched(int col, int row, int layer)
    {
        if (!_indexMap.TryGetValue((col, row, layer), out int i)) return;
        var t = _tiles[i];
        t.IsMatched = true;
        _tiles[i] = t;
    }

    public void Clear()
    {
        _tiles.Clear();
        _indexMap.Clear();
    }

    // Helpers

    private int CountRemaining()
    {
        int count = 0;
        foreach (var t in _tiles)
            if (!t.IsMatched) count++;
        return count;
    }
}
