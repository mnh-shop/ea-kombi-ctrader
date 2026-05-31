# ea-kombi-ctrader

Portfolio of algorithmic trading strategies for **cTrader Automate** (C#/.NET), ported from the [ea-kombi](https://github.com/mnh-shop/ea-kombi) Python/MQL5 project.

## Strategies

| # | Strategy | Instrument | TF | Type | File |
|---|----------|-----------|-----|------|------|
| 1 | UKOIL EW+M5 | UKOIL (Brent) | M5/H4 | Trend following | `EAKombiPortfolio.cs` |
| 2 | XAUUSD Fib Breakout | XAUUSD (Gold) | M5/H4 | Fib breakout | `EAKombiPortfolio.cs` |
| 3 | DE40 3MAF | DE40 (DAX) | H4 | EMA+Fractal trail | `EAKombiPortfolio.cs` |
| 4 | BTC EMA(30/100) | BTCUSD | D1 | EMA crossover | `EAKombiPortfolio.cs` |
| 5 | US100 Donchian | US100 (Nasdaq) | D1 | Breakout + 50% TP | `EAKombiPortfolio.cs` |
| 6 | COCOA EMA(10/30) | COCOA | D1 | EMA crossover | `EAKombiPortfolio.cs` |
| 7 | USDCAD EMA(20/50) | USDCAD | D1 | EMA trend | `EAKombiPortfolio.cs` |
| 8 | EURUSD NY Reversal | EURUSD | H1 | Session reversal | `EAKombiPortfolio.cs` |

## How to Use

1. Open **cTrader Automate** (in cTrader: Visual Studio icon → Automate)
2. Go to **My cBots** → **Import**
3. Select the `.cs` file from this repo
4. Compile and attach to a chart

## Portfolio Performance (Python backtest, $5k account)

| Metric | Value |
|--------|-------|
| Start | $5,000 |
| Final | $24,414 |
| Total PnL | +$19,414 |
| Return | +388% |
| Max DD | 4.36% |
| Strategies | 18 |
| Markets | Oil, Gold, Indices, Crypto, Forex, Softs |

## Risk Management

- Max 2% risk per trade
- Max 8% account drawdown
- All strategies independently verified
- Different instruments, low correlation

## Source Code

The Python/MQL5 originals are at [github.com/mnh-shop/ea-kombi](https://github.com/mnh-shop/ea-kombi)
