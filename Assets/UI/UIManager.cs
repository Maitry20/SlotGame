using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Shows balance, bet and win text, and controls the buttons.</summary>
public class UIManager : MonoBehaviour
{
    [SerializeField] private SlotMachine machine;
    [SerializeField] private Button spinButton;
    [SerializeField] private Button betUpButton;
    [SerializeField] private Button betDownButton;
    [SerializeField] private TMP_Text balanceText;
    [SerializeField] private TMP_Text betText;
    [SerializeField] private TMP_Text winText;

    private void Start()
    {
        winText.text = "";
        spinButton.onClick.AddListener(machine.Spin);
        betUpButton.onClick.AddListener(() => machine.ChangeBet(1));
        betDownButton.onClick.AddListener(() => machine.ChangeBet(-1));
        machine.Wallet.OnBalanceChanged += _ => Refresh();
        machine.OnBetChanged += Refresh;
        machine.OnSpinStarted += () => { winText.text = ""; Refresh(); };
        machine.OnSpinFinished += ShowResult;
        Refresh();
    }

    private void ShowResult(SpinResult result)
    {
        winText.text = result.IsWin ? $"WIN +{result.Payout}" : "Try again";
        Refresh();
    }

    /// <summary>Buttons are disabled while spinning or when the action isn't possible.</summary>
    private void Refresh()
    {
        balanceText.text = $"Balance: {machine.Wallet.Balance}";
        betText.text = $"Bet: {machine.Bet}";
        spinButton.interactable = machine.IsIdle && machine.Wallet.Balance >= machine.Bet;
        betUpButton.interactable = machine.IsIdle && machine.CanRaiseBet;
        betDownButton.interactable = machine.IsIdle && machine.CanLowerBet;
    }
}