using System.Collections.Generic;
using UnityEngine;

public class SolvableLayoutGenerator : ILayoutGenerator
{
    private readonly ITileSelectionRule _rule;   // kept for interface compatibility

    private const int MinMatch = GameController.MinMatch;  // 3
    private const int MaxAttempts = 12;

    public SolvableLayoutGenerator(ITileSelectionRule rule)
    {
        _rule = rule;
    }

    // ILayoutGenerator

    public void Generate(IBoardState board, GameSettings settings)
    {
        board.Clear();

        int iconCount = settings.ValidIconCount;
        if (iconCount == 0)
        {
            Debug.LogError("[LayoutGenerator] No valid icons in GameSettings.");
            return;
        }

        for (int attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            if (TryGenerate(board, settings, iconCount))
            {
                Debug.Log($"[LayoutGenerator] Board ready on attempt {attempt}.");
                return;
            }
            board.Clear();
        }

        Debug.LogError($"[LayoutGenerator] Gave up after {MaxAttempts} attempts.");
    }

    // Core generation

    private bool TryGenerate(IBoardState board, GameSettings settings, int iconCount)
    {
        List<(int col, int row, int layer)> positions = BuildPositions(settings);
        if (positions.Count < MinMatch) return false;

        // Group positions by layer
        var byLayer = new Dictionary<int, List<(int, int, int)>>();
        foreach (var pos in positions)
        {
            if (!byLayer.TryGetValue(pos.layer, out var list))
                byLayer[pos.layer] = list = new List<(int, int, int)>();
            list.Add(pos);
        }

        var assignments = new Dictionary<(int, int, int), int>(positions.Count);

        foreach (var layerKv in byLayer)
        {
            var layerPositions = layerKv.Value;

            Shuffle(layerPositions);

            int tileCount = layerPositions.Count - (layerPositions.Count % MinMatch);

            if (tileCount < MinMatch)
                return false;

            while (layerPositions.Count > tileCount)
                layerPositions.RemoveAt(layerPositions.Count - 1);

            var iconSlots = new List<int>(tileCount);
            int remaining = tileCount;
            int iconIndex = 0;

            while (remaining > 0)
            {
                int maxGroups = remaining / MinMatch;
                int groups = (maxGroups == 1) ? 1 : Random.Range(1, Mathf.Min(maxGroups, 2) + 1);
                int amount = groups * MinMatch;

                int icon = iconIndex % iconCount;
                for (int i = 0; i < amount; i++)
                    iconSlots.Add(icon);

                remaining -= amount;
                iconIndex++;
            }

            Shuffle(iconSlots);

            for (int i = 0; i < layerPositions.Count; i++)
                assignments[layerPositions[i]] = iconSlots[i];
        }

        // Write to board
        foreach (var pos in assignments)
            board.AddTile(new TileData(pos.Key.Item1, pos.Key.Item2, pos.Key.Item3, pos.Value));

        return VerifyTopLayerHasMoves(board);

    }

    // Verification

    private bool VerifyTopLayerHasMoves(IBoardState board)
    {
        // At least one tile must be selectable under the active rule
        // so the player has a legal first move.
        foreach (var t in board.AllTiles)
        {
            if (t.IsMatched) continue;
            if (_rule.CanSelect(t.Column, t.Row, t.Layer, board))
                return true;
        }
        return false;
    }

    // Layout patterns (unchanged shapes)

    private enum Pattern
    {
        Classic, Diamond, Cross, Checkerboard, Castle, Wings, Pagoda, Zigzag
    }

    private static List<(int, int, int)> BuildPositions(GameSettings s)
    {
        var all = (Pattern[])System.Enum.GetValues(typeof(Pattern));
        var chosen = all[Random.Range(0, all.Length)];
        Debug.Log($"[LayoutGenerator] Pattern = {chosen}");

        return chosen switch
        {
            Pattern.Classic => Classic(s),
            Pattern.Diamond => Diamond(s),
            Pattern.Cross => Cross(s),
            Pattern.Checkerboard => Checkerboard(s),
            Pattern.Castle => Castle(s),
            Pattern.Wings => Wings(s),
            Pattern.Pagoda => Pagoda(s),
            Pattern.Zigzag => Zigzag(s),
            _ => Classic(s),
        };
    }

    private static List<(int, int, int)> Classic(GameSettings s)
    {
        var list = new List<(int, int, int)>();
        for (int layer = 0; layer < s.LayerCount; layer++)
        {
            int rowStart = layer > 0 ? layer - 1 : 0;
            int colEnd = Mathf.Max(2, s.BoardColumns - layer);
            int rowEnd = Mathf.Max(rowStart + 2, s.BoardRows - layer);
            for (int c = 0; c < colEnd; c++)
                for (int r = rowStart; r < rowEnd; r++)
                    list.Add((c, r, layer));
        }
        return list;
    }

    private static List<(int, int, int)> Diamond(GameSettings s)
    {
        var list = new List<(int, int, int)>();
        int cMid = s.BoardColumns / 2, rMid = s.BoardRows / 2;
        int maxR = Mathf.Min(cMid, rMid);
        for (int layer = 0; layer < s.LayerCount; layer++)
        {
            int radius = Mathf.Max(1, maxR - layer);
            for (int c = 0; c < s.BoardColumns; c++)
                for (int r = 0; r < s.BoardRows; r++)
                {
                    int dx = c - cMid, dy = Mathf.Abs(r - rMid);
                    if (dx < 0 && layer > 0) dx += 1;
                    if (Mathf.Abs(dx) + dy <= radius) list.Add((c, r, layer));
                }
        }
        return list;
    }

    private static List<(int, int, int)> Cross(GameSettings s)
    {
        var list = new List<(int, int, int)>();
        int cMid = s.BoardColumns / 2, rMid = s.BoardRows / 2;
        int armW = Mathf.Max(1, s.BoardColumns / 4), armH = Mathf.Max(1, s.BoardRows / 4);
        for (int layer = 0; layer < s.LayerCount; layer++)
        {
            int shrink = layer;
            for (int c = shrink; c < s.BoardColumns - shrink; c++)
                for (int r = shrink; r < s.BoardRows - shrink; r++)
                {
                    bool hBar = Mathf.Abs(r - rMid) <= Mathf.Max(0, armH - shrink);
                    bool vBar = Mathf.Abs(c - cMid) <= Mathf.Max(0, armW - shrink);
                    if (hBar || vBar) list.Add((c, r, layer));
                }
        }
        return list;
    }

    private static List<(int, int, int)> Checkerboard(GameSettings s)
    {
        var list = new List<(int, int, int)>();
        for (int layer = 0; layer < s.LayerCount; layer++)
        {
            int shrink = layer, parity = layer % 2;
            for (int c = shrink; c < s.BoardColumns - shrink; c++)
                for (int r = shrink; r < s.BoardRows - shrink; r++)
                    if ((c + r) % 2 == parity) list.Add((c, r, layer));
        }
        return list;
    }

    private static List<(int, int, int)> Castle(GameSettings s)
    {
        var list = new List<(int, int, int)>();
        for (int layer = 0; layer < s.LayerCount; layer++)
        {
            int colS = layer, colE = s.BoardColumns - layer;
            int rowS = layer, rowE = s.BoardRows - layer;
            if (colE - colS < 2 || rowE - rowS < 2) continue;
            int cMid = s.BoardColumns / 2;
            for (int c = colS; c < colE; c++)
                for (int r = rowS; r < rowE; r++)
                {
                    bool border = c == colS || c == colE - 1 || r == rowS || r == rowE - 1;
                    if (border || c == cMid) list.Add((c, r, layer));
                }
        }
        return list;
    }

    private static List<(int, int, int)> Wings(GameSettings s)
    {
        var list = new List<(int, int, int)>();
        for (int layer = 0; layer < s.LayerCount; layer++)
        {
            int hShrink = layer * 2;
            int colStart = layer > 0 ? hShrink - 1 : 0;
            int rowStart = layer > 0 ? layer - 1 : 0;
            int colEnd = Mathf.Max(colStart + 2, s.BoardColumns - hShrink);
            int rowEnd = layer > 0 ? s.BoardRows - (layer - 1) : s.BoardRows;
            for (int c = colStart; c < colEnd; c++)
                for (int r = rowStart; r < rowEnd; r++)
                    list.Add((c, r, layer));
        }
        return list;
    }

    private static List<(int, int, int)> Pagoda(GameSettings s)
    {
        var list = new List<(int, int, int)>();
        int stepW = Mathf.Max(2, s.BoardColumns / Mathf.Max(1, s.LayerCount));
        int stepH = Mathf.Max(1, s.BoardRows / Mathf.Max(1, s.LayerCount));
        for (int layer = 0; layer < s.LayerCount; layer++)
        {
            int colStart = layer * (stepW / 2) - layer + 2;
            int colEnd = Mathf.Min(s.BoardColumns, colStart + stepW + (s.LayerCount - layer));
            int rowStart = layer > 0 ? layer - 1 : 0;
            int rowEnd = Mathf.Max(rowStart + 2, s.BoardRows - layer * stepH);
            for (int c = colStart; c < colEnd; c++)
                for (int r = rowStart; r < rowEnd; r++)
                    list.Add((c, r, layer));
        }
        return list;
    }

    private static List<(int, int, int)> Zigzag(GameSettings s)
    {
        var list = new List<(int, int, int)>();
        for (int layer = 0; layer < s.LayerCount; layer++)
        {
            int shrink = layer;
            for (int r = shrink; r < s.BoardRows - shrink; r++)
            {
                bool inset = (r % 2 == 1);
                int colS = shrink + (inset ? 1 : 0);
                int colE = s.BoardColumns - shrink - (inset ? 1 : 0);
                if (colE - colS < 1) continue;
                for (int c = colS; c < colE; c++)
                    list.Add((c, r, layer));
            }
        }
        return list;
    }

    // Utilities

    private static void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}