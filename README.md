# Slot Game (Unity)

## Game Overview
A 3-reel slot machine built in Unity. Choose a bet, press SPIN, and the reels stop one after another from left to right. You win when all three symbols match (a Wild matches any symbol). The payout is the bet multiplied by the symbol's multiplier.

## How to Run the WebGL Build
The build is in `Build/WebGL`. Browsers block WebGL files opened directly, so use a local server:

    cd Build/WebGL
    python3 -m http.server 8000

Then open http://localhost:8000

Live link (GitHub Pages): https://maitry20.github.io/SlotGame/Build/WebGL/

## Features
- Weighted RNG: rarer symbols appear less often and pay more
- Smooth reel scrolling with staggered, eased stops and a small bounce
- Adjustable bet (10 / 20 / 50 / 100) with balance and win display
- The Spin button is disabled while spinning or when the balance is too low


## Approach
- **Result first, animation second.** `RngService` decides the outcome when the spin starts, and the reels then animate to land on it. This keeps the outcome fair and independent of the animation.
- **Weighted symbols.** Each symbol is a `SymbolData` ScriptableObject with a weight (rarity) and a payout multiplier, so the odds can be tuned without touching code.
- **Separation of concerns.** `SlotMachine` runs the game flow, `Reel` handles scrolling and stopping, `PayoutCalculator` checks wins, `WalletManager` holds the balance (it can never go negative), and `UIManager` updates the screen.

## Project Structure
    Assets/Scripts/Core      SlotMachine
    Assets/Scripts/Reels     Reel
    Assets/Scripts/Data      SymbolData
    Assets/Scripts/Services  RngService, PayoutCalculator, WalletManager
    Assets/Scripts/UI        UIManager

## Possible Improvements
- Sound effects and win particles
- Free spins on a scatter symbol
- Multiple paylines
