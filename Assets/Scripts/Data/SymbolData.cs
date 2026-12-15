using UnityEngine;

/// <summary>Defines one slot symbol: its look, rarity and payout.</summary>
[CreateAssetMenu(menuName = "Slot/Symbol")]
public class SymbolData : ScriptableObject
{
    public string symbolId;
    public Sprite sprite;
    [Min(1)] public int weight = 10;          // higher = appears more often
    [Min(1)] public int payoutMultiplier = 5; // bet x this on a win
    public bool isWild;                       // bonus: matches any symbol
}