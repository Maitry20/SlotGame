using System;

/// <summary>Holds the player's credits. Balance can never go negative.</summary>
public class WalletManager
{
    public int Balance { get; private set; }
    public event Action<int> OnBalanceChanged;

    public WalletManager(int startingBalance) { Balance = startingBalance; }

    /// <summary>Takes the bet; returns false if the player can't afford it.</summary>
    public bool TryDeduct(int amount)
    {
        if (amount > Balance) return false;
        Balance -= amount;
        OnBalanceChanged?.Invoke(Balance);
        return true;
    }

    public void Add(int amount)
    {
        Balance += amount;
        OnBalanceChanged?.Invoke(Balance);
    }
}