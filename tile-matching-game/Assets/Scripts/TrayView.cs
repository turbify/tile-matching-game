using System.Collections.Generic;
using UnityEngine;

public class TrayView : MonoBehaviour
{
    [SerializeField] private GameSettings _settings;

    [Header("Layout")]
    [SerializeField] private float _slotSize = 0.9f;   // visual size of each tile square
    [SerializeField] private float _slotSpacing = 1.1f;   // centre-to-centre distance

    [Header("Colors")]
    [SerializeField] private Color _emptySlotColor = new Color(0.25f, 0.25f, 0.30f, 0.7f);

    // Runtime

    private IGameEvents _events;

    private readonly List<SlotVisual> _slots = new();

    // Inner type

    private class SlotVisual
    {
        public GameObject Root;
        public GameObject IconGo;
        public int IconIndex = -1;
    }

    // Init

    public void Initialise(IGameEvents events)
    {
        _events = events;
        _events.OnTrayChanged += HandleTrayChanged;
        _events.OnTrayMatch += HandleTrayMatch;
        _events.OnGameReset += HandleGameReset;

        BuildSlots();
    }

    // Event handlers

    private void HandleTrayChanged(TrayState tray)
    {
        for (int i = 0; i < TrayState.MaxSlots; i++)
        {
            var slot = _slots[i];

            if (i < tray.Count)
            {
                int icon = tray.Slots[i].IconIndex;
                if (slot.IconIndex != icon)
                    SetSlotIcon(slot, icon);
            }
            else
            {
                ClearSlotIcon(slot);
            }
        }
    }

    private void HandleTrayMatch(List<TileData> matched)
    {
        int icon = matched[0].IconIndex;
    }

    private void HandleGameReset()
    {
        foreach (var slot in _slots)
            ClearSlotIcon(slot);
    }

    // Slot construction

    private void BuildSlots()
    {
        float totalWidth = (TrayState.MaxSlots - 1) * _slotSpacing;
        float startX = -totalWidth / 2f;

        for (int i = 0; i < TrayState.MaxSlots; i++)
        {
            float x = startX + i * _slotSpacing;
            Vector3 pos = transform.position + new Vector3(x, 0f, 0f);

            // Background quad
            var bgGo = CreateQuad($"Slot_{i}_bg", pos, transform, _slotSize, _emptySlotColor, 0);

            var sv = new SlotVisual { Root = bgGo };
            _slots.Add(sv);
        }
    }

    // Slot helpers

    private void SetSlotIcon(SlotVisual slot, int iconIndex)
    {
        slot.IconIndex = iconIndex;

        // Destroy old icon if any
        if (slot.IconGo != null)
            Destroy(slot.IconGo);

        // Create icon quad slightly in front (+z = lower value = in front in 2-D)
        Vector3 iconPos = slot.Root.transform.position + new Vector3(0f, 0f, -0.1f);
        float iconSize = _slotSize * 0.75f;

        Sprite sprite = (_settings != null && iconIndex >= 0 && iconIndex < _settings.TileIcons.Length)
            ? _settings.TileIcons[iconIndex]
            : null;

        slot.IconGo = CreateQuad($"Slot_icon_{iconIndex}", iconPos,
                                  slot.Root.transform, iconSize, Color.white, 1, sprite);
    }

    private void ClearSlotIcon(SlotVisual slot)
    {
        slot.IconIndex = -1;

        if (slot.IconGo != null)
        {
            Destroy(slot.IconGo);
            slot.IconGo = null;
        }
    }


    // Quad factory

    private static GameObject CreateQuad(string name, Vector3 pos, Transform parent,
                                          float size, Color color, int sortingOrder,
                                          Sprite sprite = null)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, worldPositionStays: true);
        go.transform.position = pos;
        go.transform.localScale = Vector3.one * size;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sortingOrder = sortingOrder;
        sr.color = color;

        if (sprite != null)
        {
            sr.sprite = sprite;
        }
        else
        {
            // Use Unity's built-in white square sprite as a solid background
            sr.sprite = GetWhiteSprite();
        }

        return go;
    }

    private static Sprite _whiteSprite;
    private static Sprite GetWhiteSprite()
    {
        if (_whiteSprite != null) return _whiteSprite;
        var tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        _whiteSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        return _whiteSprite;
    }

    // Cleanup

    private void OnDestroy()
    {
        if (_events == null) return;
        _events.OnTrayChanged -= HandleTrayChanged;
        _events.OnTrayMatch -= HandleTrayMatch;
        _events.OnGameReset -= HandleGameReset;
    }
}