using System.Linq;

public readonly struct SpinResult
{
    public readonly bool IsWin;
    public readonly int Payout;
    public SpinResult(bool isWin, int payout) { IsWin = isWin; Payout = payout; }
}

public static class PayoutCalculator
{
    /// <summary>Win when all reels show the same symbol (wilds match anything).</summary>
    public static SpinResult Evaluate(SymbolData[] result, int bet)
    {
        var anchor = result.FirstOrDefault(s => !s.isWild);

        // All wilds: pay using the wild's own multiplier.
        if (anchor == null)
            return new SpinResult(true, bet * result[0].payoutMultiplier);

        bool allMatch = result.All(s => s.isWild || s == anchor);
        return allMatch
            ? new SpinResult(true, bet * anchor.payoutMultiplier)
            : new SpinResult(false, 0);
    }
}