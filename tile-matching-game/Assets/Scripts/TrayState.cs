using System.Collections.Generic;

public class TrayState
{
    public const int MaxSlots = 7;
    private const int MinMatch = GameController.MinMatch; // 3

    private readonly List<TileData> _slots = new(MaxSlots);

    public IReadOnlyList<TileData> Slots => _slots;
    public int Count => _slots.Count;
    public bool IsFull => _slots.Count >= MaxSlots;

    // Public API

    public List<TileData> AddTile(TileData tile, out bool trayFull)
    {
        trayFull = false;

        if (IsFull)
        {
            trayFull = true;
            return null;
        }

        // Insert next to existing same-icon tiles (if any), otherwise at end.
        int insertAt = FindInsertPosition(tile.IconIndex);
        _slots.Insert(insertAt, tile);

        // Scan for a matching run starting from where we inserted.
        return TryCollectMatch(insertAt);
    }

    public void Clear() => _slots.Clear();

    // Private helpers

    private int FindInsertPosition(int iconIndex)
    {
        // Walk backwards to find the last occurrence of the same icon,
        // then insert right after it so the new tile sits at the end of its group.
        for (int i = _slots.Count - 1; i >= 0; i--)
        {
            if (_slots[i].IconIndex == iconIndex)
                return i + 1;
        }
        return _slots.Count;
    }

    private List<TileData> TryCollectMatch(int pivot)
    {
        if (_slots.Count < MinMatch) return null;

        int icon = _slots[pivot].IconIndex;

        // Find contiguous block of same icon that includes pivot
        int start = pivot;
        while (start > 0 && _slots[start - 1].IconIndex == icon) start--;

        int end = pivot;
        while (end < _slots.Count - 1 && _slots[end + 1].IconIndex == icon) end++;

        int runLength = end - start + 1;
        if (runLength < MinMatch) return null;

        // Take exactly MinMatch tiles
        var matched = new List<TileData>(runLength);
        for (int i = start; i <= end; i++)
            matched.Add(_slots[i]);

        _slots.RemoveRange(start, runLength);
        return matched;
    }
}
