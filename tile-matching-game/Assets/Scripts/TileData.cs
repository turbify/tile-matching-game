public struct TileData
{
    public int Column;
    public int Row;
    public int Layer;
    public int IconIndex;   // index into GameSettings.TileIcons
    public bool IsMatched;

    public TileData(int column, int row, int layer, int iconIndex)
    {
        Column    = column;
        Row       = row;
        Layer     = layer;
        IconIndex = iconIndex;
        IsMatched = false;
    }

    public (int col, int row, int layer) Key => (Column, Row, Layer);

    public override string ToString() =>
        $"Tile[{Column},{Row},{Layer}] Icon={IconIndex} Matched={IsMatched}";
}
