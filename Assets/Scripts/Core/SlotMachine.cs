using System;
using System.Collections;
using System.Linq;
using UnityEngine;

/// <summary>Controls one round: bet, spin, stop, evaluate, pay.</summary>
public class SlotMachine : MonoBehaviour
{
    public enum GameState { Idle, Spinning }

    [SerializeField] private Reel[] reels;
    [SerializeField] private SymbolData[] symbols;
    [SerializeField] private int startingBalance = 1000;
    [SerializeField] private int bet = 10;
    [SerializeField] private float spinTime = 1f;      // seconds before the first reel stops
    [SerializeField] private float stopStagger = 0.3f; // extra delay between reel stops

    private RngService _rng;
    private WalletManager _wallet;
    private GameState _state = GameState.Idle;

    public WalletManager Wallet => _wallet;
    public int Bet => bet;
    public bool IsIdle => _state == GameState.Idle;
    public event Action OnSpinStarted;
    public event Action<SpinResult> OnSpinFinished;

    private void Awake()
    {
        _rng = new RngService();
        _wallet = new WalletManager(startingBalance);
    }

    /// <summary>Called by the Spin button.</summary>
    [ContextMenu("Spin")]
    public void Spin()
    {
        if (_state != GameState.Idle) return;
        if (!_wallet.TryDeduct(bet)) { Debug.Log("Not enough credits"); return; }
        StartCoroutine(SpinRoutine());
    }

    private IEnumerator SpinRoutine()
    {
        _state = GameState.Spinning;
        OnSpinStarted?.Invoke();

        // 1. Decide the outcome FIRST. The animation only displays it.
        SymbolData[] outcome = reels.Select(_ => _rng.PickSymbol(symbols)).ToArray();

        // 2. Spin all reels.
        foreach (var reel in reels) reel.StartSpin();
        yield return new WaitForSeconds(spinTime);

        // 3. Stop reels left to right, each landing on its chosen symbol.
        for (int i = 0; i < reels.Length; i++)
        {
            yield return reels[i].StopAt(outcome[i]);
            yield return new WaitForSeconds(stopStagger);
        }

        // 4. Evaluate and pay.
        SpinResult result = PayoutCalculator.Evaluate(outcome, bet);
        if (result.IsWin) _wallet.Add(result.Payout);

        Debug.Log($"{string.Join(" | ", outcome.Select(s => s.symbolId))}  " +
                  $"{(result.IsWin ? "WIN +" + result.Payout : "lose")}  balance={_wallet.Balance}");

        _state = GameState.Idle;
        OnSpinFinished?.Invoke(result);
    }
}