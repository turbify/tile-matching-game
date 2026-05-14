using System.Collections.Generic;

public interface IReadOnlyBoardState
{
    IReadOnlyList<TileData> AllTiles { get; }

    bool TileExists(int col, int row, int layer);

    bool IsTileMatched(int col, int row, int layer);

    int GetIconIndex(int col, int row, int layer);

    int RemainingTileCount { get; }
}
