using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public class TileView : MonoBehaviour
{
    // Inspector

    [Header("Renderers")]
    [SerializeField] private SpriteRenderer _bgRenderer;    // root — tile background
    [SerializeField] private SpriteRenderer _iconRenderer;  // child — icon on top

    [Header("Colors")]
    [SerializeField] private Color _normalColor  = Color.white;
    [SerializeField] private Color _blockedColor = new Color(0.55f, 0.55f, 0.6f, 1f);  // grey-blue
    [SerializeField] private Color _matchedColor = new Color(0.4f, 1f, 0.4f, 1f);      // green flash

    // State

    private enum VisualState { Normal, Blocked, Matched }
    private VisualState _state = VisualState.Normal;

    private int _column, _row, _layer;
    private GameInstaller _installer;

    // Init

    public void Initialise(int col, int row, int layer, Sprite icon, GameInstaller installer)
    {
        _column    = col;
        _row       = row;
        _layer     = layer;
        _installer = installer;

        if (_iconRenderer != null) _iconRenderer.sprite = icon;

        ApplyState(VisualState.Normal);
    }

    // Public visual API

    public void SetBlocked(bool blocked)
    {
        if (_state == VisualState.Matched) return;
        ApplyState(blocked ? VisualState.Blocked : VisualState.Normal);
    }

    public void PlayMatchedAndHide()
    {
        ApplyState(VisualState.Matched);
        Invoke(nameof(Hide), 0.28f);
    }

    public void Show() => gameObject.SetActive(true);
    public void Hide() => gameObject.SetActive(false);

    // Unity

    private void OnMouseDown()
    {
        _installer?.OnTileViewTapped(_column, _row, _layer);
    }

    // Internals

    private void ApplyState(VisualState state)
    {
        _state = state;

        Color bgColor = state switch
        {
            VisualState.Blocked => _blockedColor,
            VisualState.Matched => _matchedColor,
            _                   => _normalColor,
        };

        if (_bgRenderer != null)
            _bgRenderer.color = bgColor;

        if (_iconRenderer != null)
            _iconRenderer.color = (state == VisualState.Blocked)
                ? new Color(0.6f, 0.6f, 0.6f, 0.7f)
                : Color.white;
    }
}
