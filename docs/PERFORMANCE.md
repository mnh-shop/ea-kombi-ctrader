# Performance Summary

Backtested on $5,000 account, June 2022 – May 2026 (48 months).

## V11 Portfolio — 18 Strategies

```
Start:  $5,000
Final:  $24,414
PnL:    +$19,414
Return: +388.29%
Max DD: 4.36%
```

## Per-Strategy Breakdown

| Strategy | Trades | WR | PF | DD | PnL |
|---|---|---|---|---|---|
| UKOIL EW+M5 | 110 | 76.4% | 7.9 | 3.4% | +$16,960 |
| XAUUSD Fib | 159 | 41.5% | 1.9 | 7.6% | +$5,241 |
| DE40 3MAF | 163 | 41.1% | 15.7 | 2.3% | +$5,296 |
| BTC EMA(30/100) | 7 | 42.9% | 3.0 | 3.5% | +$740 |
| BTC Donchian | 20 | 35.0% | 1.6 | 3.8% | +$581 |
| BTC RSI | 15 | 40.0% | 2.2 | 2.6% | +$434 |
| US100 Donchian | 36 | 69.4% | 2.3 | 3.5% | +$1,534 |
| UKOIL BBRSI | 58 | 62.1% | 1.7 | 3.5% | +$1,491 |
| USOIL BBRSI | 7 | 57.1% | 1.8 | 4.4% | +$729 |
| USOIL Donchian | 19 | 57.9% | 1.2 | 6.1% | +$308 |
| EURUSD NY Rev | 9 | 66.7% | 2.4 | 2.2% | +$318 |
| USDCAD EMA | 12 | 75.0% | 3.6 | 2.5% | +$1,437 |
| AUDUSD EMA | 11 | 72.7% | 1.9 | 3.4% | +$452 |
| XAUUSD Fakeout | 5 | 60.0% | 4.1 | 1.2% | +$373 |
| EURGBP Fakeout | 6 | 33.3% | 2.4 | 1.2% | +$213 |
| GBPUSD Fakeout | 10 | 30.0% | 1.8 | 1.2% | +$266 |
| **COCOA EMA** | **14** | **71.4%** | **5.4** | **4.2%** | **+$3,337** |
| **COFFEE BBRSI** | **3** | **66.7%** | **8.8** | **0.0%** | **+$33** |

## Markets Covered

- Oil (Brent, WTI)
- Gold
- Indices (DAX, Nasdaq)
- Crypto (Bitcoin)
- Forex (EUR, GBP, USD, CAD, AUD)
- Soft Commodities (Cocoa, Coffee)

## Full backtest data

Run with: `PYTHONPATH=. python3 engine/combined_bt.py`
Requires: Python 3.9+, pandas, numpy, yfinance, histdata
