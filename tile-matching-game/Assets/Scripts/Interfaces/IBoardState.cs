public interface IBoardState : IReadOnlyBoardState
{
    void AddTile(TileData tile);
    void MarkMatched(int col, int row, int layer);
    void Clear();
}
