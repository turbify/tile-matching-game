using System.Collections.Generic;

public interface ITileSelectionRule
{
    bool CanSelect(int col, int row, int layer, IReadOnlyBoardState board);
}
