using System.Collections.Generic;

public class MahjongSelectionRule : ITileSelectionRule
{
    private const float ColOffsetPerLayer = 0.55f;   // LayerOffset  / TileWidth
    private const float RowOffsetPerLayer = 0.70f;   // LayerYOffset / TileHeight

    public bool CanSelect(int col, int row, int layer, IReadOnlyBoardState board)
    {
        return !IsCovered(col, row, layer, board);
    }

    // Private helpers

    private static bool IsCovered(int col, int row, int layer, IReadOnlyBoardState board)
    {
        foreach (var t in board.AllTiles)
        {
            if (t.IsMatched) continue;
            if (t.Layer <= layer) continue;

            int dLayer = t.Layer - layer;
            float visCol = t.Column + dLayer * ColOffsetPerLayer;
            float visRow = t.Row + dLayer * RowOffsetPerLayer;

            if (Abs(visCol - col) < 1f && Abs(visRow - row) < 1f)
                return true;
        }
        return false;
    }

    private static float Abs(float v) => v < 0f ? -v : v;
}