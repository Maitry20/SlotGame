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
    [SerializeField] private int[] betOptions = { 10, 20, 50, 100 };
    [SerializeField] private float spinTime = 1f;
    [SerializeField] private float stopStagger = 0.3f;

    private RngService _rng;
    private WalletManager _wallet;
    private GameState _state = GameState.Idle;
    private int _betIndex;

    public WalletManager Wallet => _wallet;
    public int Bet => betOptions[_betIndex];
    public bool IsIdle => _state == GameState.Idle;
    public bool CanRaiseBet => _betIndex < betOptions.Length - 1;
    public bool CanLowerBet => _betIndex > 0;
    public event Action OnSpinStarted;
    public event Action OnBetChanged;
    public event Action<SpinResult> OnSpinFinished;

    private void Awake()
    {
        _rng = new RngService();
        _wallet = new WalletManager(startingBalance);
    }

    /// <summary>Move the bet up (+1) or down (-1) through the bet options.</summary>
    public void ChangeBet(int direction)
    {
        if (!IsIdle) return;
        _betIndex = Mathf.Clamp(_betIndex + direction, 0, betOptions.Length - 1);
        OnBetChanged?.Invoke();
    }

    [ContextMenu("Spin")]
    public void Spin()
    {
        if (_state != GameState.Idle) return;
        if (!_wallet.TryDeduct(Bet)) { Debug.Log("Not enough credits"); return; }
        StartCoroutine(SpinRoutine());
    }

    private IEnumerator SpinRoutine()
    {
        _state = GameState.Spinning;
        OnSpinStarted?.Invoke();

        // Decide the outcome FIRST; the animation only displays it.
        SymbolData[] outcome = reels.Select(_ => _rng.PickSymbol(symbols)).ToArray();

        foreach (var reel in reels) reel.StartSpin();
        yield return new WaitForSeconds(spinTime);

        for (int i = 0; i < reels.Length; i++)
        {
            yield return reels[i].StopAt(outcome[i]);
            yield return new WaitForSeconds(stopStagger);
        }

        SpinResult result = PayoutCalculator.Evaluate(outcome, Bet);
        if (result.IsWin) _wallet.Add(result.Payout);

        _state = GameState.Idle;
        OnSpinFinished?.Invoke(result);
    }
}