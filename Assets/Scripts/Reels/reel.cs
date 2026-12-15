using System.Collections;
using UnityEngine;

/// <summary>
/// One vertical reel. A strip of symbols scrolls down; symbols leaving the bottom
/// are recycled at the top. The final symbol is chosen by the game (not the animation).
/// </summary>
public class Reel : MonoBehaviour
{
    private enum State { Idle, Spinning, Stopping }

    [Header("Symbols")]
    [SerializeField] private SymbolData[] symbolPool;   // drag the 4 symbol assets here

    [Header("Layout")]
    [SerializeField] private int visibleRows = 3;
    [SerializeField] private float rowHeight = 0.7f;
    [SerializeField] private float symbolMaxWidth = 1.0f;
    [SerializeField] private string sortingLayer = "Reels";

    [Header("Motion")]
    [SerializeField] private float spinSpeed = 10f;     // units per second
    [SerializeField] private float overshoot = 0.12f;   // bounce, as a fraction of a row
    [SerializeField] private float settleTime = 0.18f;  // time to return from the bounce

    private SymbolData[] _data;            // _data[0] = top slot (hidden), last = bottom (hidden)
    private SpriteRenderer[] _renderers;
    private int _slotCount;
    private State _state = State.Idle;

    private float _scroll;                 // total distance scrolled
    private int _shifts;                   // how many full rows have scrolled past
    private int _finalShifts;              // total shifts when stopping
    private int _targetShift;              // which shift brings in the target symbol
    private SymbolData _target;

    /// <summary>Slot index of the win row (middle row).</summary>
    private int WinSlot => 1 + visibleRows / 2;

    /// <summary>The symbol currently on the win line.</summary>
    public SymbolData WinLineSymbol => _data[WinSlot];

    private void Awake()
    {
        _slotCount = visibleRows + 2;      // one hidden slot above and below the window
        _data = new SymbolData[_slotCount];
        _renderers = new SpriteRenderer[_slotCount];

        for (int i = 0; i < _slotCount; i++)
        {
            var go = new GameObject($"Slot_{i}");
            go.transform.SetParent(transform, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingLayerName = sortingLayer;
            _renderers[i] = sr;
            _data[i] = RandomSymbol();
            ApplySprite(i);
        }
        Layout(0f);
    }

    private void Update()
    {
        if (_state == State.Spinning)
            Advance(_scroll + spinSpeed * Time.deltaTime);
    }

    /// <summary>Start scrolling at constant speed.</summary>
    public void StartSpin()
    {
        _state = State.Spinning;
    }

    /// <summary>Slow down and land with the given symbol on the win line.</summary>
    public IEnumerator StopAt(SymbolData target)
    {
        _target = target;
        _state = State.Stopping;

        // Enough shifts so every visible slot is filled by NEW symbols.
        _finalShifts = _shifts + _slotCount;
        // Symbol brought in by shift j ends up in slot (finalShifts - j).
        _targetShift = _finalShifts - WinSlot;

        float start = _scroll;
        float end = _finalShifts * rowHeight + overshoot * rowHeight;
        // Ease-out starts at 3x average speed, so this matches the spin speed (no jerk).
        float duration = Mathf.Max(0.3f, 3f * (end - start) / spinSpeed);

        // Phase 1: decelerate past the final position.
        for (float t = 0f; t < duration;)
        {
            t += Time.deltaTime;
            float k = 1f - Mathf.Pow(1f - Mathf.Clamp01(t / duration), 3f);
            Advance(Mathf.Lerp(start, end, k));
            yield return null;
        }

        // Phase 2: small bounce back to the exact resting position.
        float rest = _finalShifts * rowHeight;
        for (float t = 0f; t < settleTime;)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / settleTime));
            Advance(Mathf.Lerp(end, rest, k));
            yield return null;
        }

        // Snap exactly onto the grid and reset counters.
        while (_shifts < _finalShifts) Shift();
        _scroll = 0f;
        _shifts = 0;
        Layout(0f);
        _state = State.Idle;
    }

    /// <summary>Move the strip to a scroll position, recycling symbols as rows pass.</summary>
    private void Advance(float newScroll)
    {
        _scroll = newScroll;
        int due = Mathf.FloorToInt(_scroll / rowHeight + 0.0001f);
        if (_state == State.Stopping) due = Mathf.Min(due, _finalShifts);

        while (_shifts < due) Shift();
        Layout(_scroll - _shifts * rowHeight);
    }

    /// <summary>Move every symbol down one slot; a new symbol enters at the top.</summary>
    private void Shift()
    {
        _shifts++;
        for (int k = _slotCount - 1; k > 0; k--) _data[k] = _data[k - 1];

        // The chosen result enters at exactly the right moment; everything else is filler.
        _data[0] = (_state == State.Stopping && _shifts == _targetShift) ? _target : RandomSymbol();

        for (int k = 0; k < _slotCount; k++) ApplySprite(k);
    }

    /// <summary>Place each slot; offset is how far the strip has moved down from the grid.</summary>
    private void Layout(float offset)
    {
        for (int k = 0; k < _slotCount; k++)
        {
            float y = ((_slotCount - 1) / 2f - k) * rowHeight - offset;
            _renderers[k].transform.localPosition = new Vector3(0f, y, 0f);
        }
    }

    private void ApplySprite(int slot)
    {
        var sr = _renderers[slot];
        sr.sprite = _data[slot].sprite;
        // Fit every symbol into the same box so they look consistent.
        Vector2 size = sr.sprite.bounds.size;
        float scale = Mathf.Min(symbolMaxWidth / size.x, rowHeight * 0.9f / size.y);
        sr.transform.localScale = Vector3.one * scale;
    }

    // Filler symbols are visual only; the real outcome comes from the RNG service.
    private SymbolData RandomSymbol() => symbolPool[Random.Range(0, symbolPool.Length)];

    // ---- Temporary test helper (remove later) ----
    [ContextMenu("Test Spin")]
    private void TestSpin() => StartCoroutine(TestRoutine());

    private IEnumerator TestRoutine()
    {
        StartSpin();
        yield return new WaitForSeconds(1f);
        yield return StopAt(symbolPool[Random.Range(0, symbolPool.Length)]);
    }
}