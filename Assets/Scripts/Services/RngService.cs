using System.Collections.Generic;
using System.Linq;

/// <summary>Single place where all game randomness happens (weighted picks).</summary>
public class RngService
{
    private readonly System.Random _rng = new System.Random();

    /// <summary>Picks a symbol; higher weight means more likely.</summary>
    public SymbolData PickSymbol(IReadOnlyList<SymbolData> symbols)
    {
        int total = symbols.Sum(s => s.weight);
        int roll = _rng.Next(0, total);          // 0 .. total-1
        foreach (var s in symbols)
        {
            if (roll < s.weight) return s;
            roll -= s.weight;
        }
        return symbols[symbols.Count - 1];       // safety fallback
    }
}