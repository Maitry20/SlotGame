using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Shows balance, bet and win text, and controls the Spin button.</summary>
public class UIManager : MonoBehaviour
{
    [SerializeField] private SlotMachine machine;
    [SerializeField] private Button spinButton;
    [SerializeField] private TMP_Text balanceText;
    [SerializeField] private TMP_Text betText;
    [SerializeField] private TMP_Text winText;

    private void Start()
    {
    winText.text = "";   // hide the default text until the first spin
    spinButton.onClick.AddListener(machine.Spin);
    machine.Wallet.OnBalanceChanged += _ => Refresh();
    machine.OnSpinStarted += () => { winText.text = ""; Refresh(); };
    machine.OnSpinFinished += ShowResult;
    Refresh();
    }

    private void ShowResult(SpinResult result)
    {
        winText.text = result.IsWin ? $"WIN +{result.Payout}" : "Hard Luck!!";
        Refresh();
    }

    /// <summary>Updates the texts; the button is off while spinning or if the player can't afford the bet.</summary>
    private void Refresh()
    {
        balanceText.text = $"Balance: {machine.Wallet.Balance}";
        betText.text = $"Bet: {machine.Bet}";
        spinButton.interactable = machine.IsIdle && machine.Wallet.Balance >= machine.Bet;
    }
}