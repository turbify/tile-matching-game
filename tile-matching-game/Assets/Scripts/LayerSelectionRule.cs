public class LayerSelectionRule : ITileSelectionRule
{
    public bool CanSelect(int col, int row, int layer, IReadOnlyBoardState board)
    {
        int activeLayer = GetActiveLayer(board);
        return layer == activeLayer;
    }

    public static int GetActiveLayer(IReadOnlyBoardState board)
    {
        int highest = -1;
        foreach (var t in board.AllTiles)
            if (!t.IsMatched && t.Layer > highest)
                highest = t.Layer;
        return highest;
    }
}
