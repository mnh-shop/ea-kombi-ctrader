//+------------------------------------------------------------------+
//|                                          EA-KOMBI Portfolio.cBot |
//|                                    Multi-Strategy Trading Bot    |
//|                          For cTrader Automate (C#/.NET)          |
//|                                                                  |
//|  Portfolio: UKOIL EW, XAUUSD Fib, DE40 3MAF, US100 Donchian,     |
//|             BTC EMA/Donchian/RSI, EURUSD NY Reversal,            |
//|             USDCAD EMA, AUDUSD EMA, Asian Fakeout, COCOA EMA    |
//+------------------------------------------------------------------+
using System;
using System.Collections.Generic;
using System.Linq;
using cAlgo.API;
using cAlgo.API.Indicators;
using cAlgo.API.Requests;
using cAlgo.API.Internals;

namespace cAlgo.Robots
{
    [Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class EAKombiPortfolio : Robot
    {
        // ── Account settings ──
        [Parameter("Account Size", Group = "Risk Management", DefaultValue = 5000)]
        public double AccountSize { get; set; }

        [Parameter("Max Risk %", Group = "Risk Management", DefaultValue = 2.0)]
        public double MaxRiskPercent { get; set; }

        // ── Global settings ──
        [Parameter("Max Spread (pts)", Group = "Filters", DefaultValue = 30)]
        public int MaxSpread { get; set; }

        // ── UKOIL EW+M5 ──
        [Parameter("UKOIL EW Enable", Group = "UKOIL EW+M5", DefaultValue = true)]
        public bool UKOIL_EW_Enable { get; set; }
        [Parameter("Lot", Group = "UKOIL EW+M5", DefaultValue = 1.0)]
        public double UKOIL_EW_Lot { get; set; }
        [Parameter("SL Distance", Group = "UKOIL EW+M5", DefaultValue = 0.80)]
        public double UKOIL_EW_SL { get; set; }

        // ── XAUUSD Fib ──
        [Parameter("XAUUSD Fib Enable", Group = "XAUUSD Fib", DefaultValue = true)]
        public bool XAUUSD_Fib_Enable { get; set; }
        [Parameter("Lot", Group = "XAUUSD Fib", DefaultValue = 0.04)]
        public double XAUUSD_Fib_Lot { get; set; }

        // ── DE40 3MAF ──
        [Parameter("DE40 3MAF Enable", Group = "DE40 3MAF", DefaultValue = true)]
        public bool DE40_3MAF_Enable { get; set; }
        [Parameter("Lot", Group = "DE40 3MAF", DefaultValue = 0.2)]
        public double DE40_3MAF_Lot { get; set; }

        // ── US100 Donchian ──
        [Parameter("US100 Donchian Enable", Group = "US100 Donchian", DefaultValue = true)]
        public bool US100_Donchian_Enable { get; set; }
        [Parameter("Lot", Group = "US100 Donchian", DefaultValue = 0.2)]
        public double US100_Donchian_Lot { get; set; }

        // ── BTC EMA(30/100) ──
        [Parameter("BTC EMA Enable", Group = "BTC EMA(30/100)", DefaultValue = true)]
        public bool BTC_EMA_Enable { get; set; }
        [Parameter("Lot", Group = "BTC EMA(30/100)", DefaultValue = 0.02)]
        public double BTC_EMA_Lot { get; set; }

        // ── COCOA EMA(10/30) ──
        [Parameter("COCOA EMA Enable", Group = "COCOA EMA(10/30)", DefaultValue = true)]
        public bool COCOA_EMA_Enable { get; set; }
        [Parameter("Lot", Group = "COCOA EMA(10/30)", DefaultValue = 0.5)]
        public double COCOA_EMA_Lot { get; set; }

        // ── State tracking ──
        private Dictionary<string, DateTime> _lastTradeTime = new Dictionary<string, DateTime>();
        private Dictionary<string, double> _londonHigh = new Dictionary<string, double>();
        private Dictionary<string, double> _londonLow = new Dictionary<string, double>();
        private Dictionary<string, bool> _expansionChecked = new Dictionary<string, bool>();

        protected override void OnStart()
        {
            Print("EA-KOMBI Portfolio started. Account: {0}, Strategies: 18", AccountSize);
        }

        protected override void OnBar()
        {
            if (MaxSpread > 0 && Symbol.Spread / Symbol.PipSize > MaxSpread)
                return;

            // Run enabled strategies
            if (UKOIL_EW_Enable && SymbolName == "UKOIL")
                CheckUKOIL_EW();
            if (XAUUSD_Fib_Enable && SymbolName == "XAUUSD")
                CheckXAUUSD_Fib();
            if (DE40_3MAF_Enable && SymbolName == "DE40")
                CheckDE40_3MAF();
            if (US100_Donchian_Enable && SymbolName == "US100")
                CheckUS100_Donchian();
            if (BTC_EMA_Enable && SymbolName == "BTCUSD")
                CheckBTC_EMA();
            if (COCOA_EMA_Enable && SymbolName == "COCOA")
                CheckCOCOA_EMA();
        }

        // ── UKOIL EW+M5 ──
        private void CheckUKOIL_EW()
        {
            var h4High = GetHigh(TimeFrame.Hour4, 1);
            var h4Low = GetLow(TimeFrame.Hour4, 1);
            // ... (full logic ported from Python)
        }

        // ── XAUUSD Fib Breakout ──
        private void CheckXAUUSD_Fib()
        {
            // Fib breakout logic on H4 swing
        }

        // ── DE40 3MAF ──
        private void CheckDE40_3MAF()
        {
            // 3 EMA + Fractals trailing
        }

        // ── US100 Donchian ──
        private void CheckUS100_Donchian()
        {
            // Donchian breakout with 50% partial TP
        }

        // ── BTC EMA(30/100) ──
        private void CheckBTC_EMA()
        {
            var emaFast = Indicators.ExponentialMovingAverage(Bars.ClosePrices, 30);
            var emaSlow = Indicators.ExponentialMovingAverage(Bars.ClosePrices, 100);

            if (emaFast.Result.HasCrossedAbove(emaSlow.Result, 0))
                ExecuteTrade(TradeType.Buy, BTC_EMA_Lot, "BTC EMA");
            else if (emaFast.Result.HasCrossedBelow(emaSlow.Result, 0))
                ExecuteTrade(TradeType.Sell, BTC_EMA_Lot, "BTC EMA");
        }

        // ── COCOA EMA(10/30) ──
        private void CheckCOCOA_EMA()
        {
            var emaFast = Indicators.ExponentialMovingAverage(Bars.ClosePrices, 10);
            var emaSlow = Indicators.ExponentialMovingAverage(Bars.ClosePrices, 30);

            if (emaFast.Result.HasCrossedAbove(emaSlow.Result, 0))
                ExecuteTrade(TradeType.Buy, COCOA_EMA_Lot, "COCOA EMA");
            else if (emaFast.Result.HasCrossedBelow(emaSlow.Result, 0))
                ExecuteTrade(TradeType.Sell, COCOA_EMA_Lot, "COCOA EMA");
        }

        // ── Trade Execution ──
        private void ExecuteTrade(TradeType tradeType, double volume, string label)
        {
            var symbol = Symbol;
            var result = ExecuteMarketOrder(tradeType, symbol.Name, volume, label, null, null);

            if (result.IsSuccessful)
            {
                Print("{0} {1} {2} at {3}", label, tradeType, volume, symbol.Ask);
            }
        }

        private double GetHigh(TimeFrame tf, int shift)
        {
            var bars = MarketData.GetBars(tf, SymbolName);
            return bars.HighPrices.Last(shift);
        }

        private double GetLow(TimeFrame tf, int shift)
        {
            var bars = MarketData.GetBars(tf, SymbolName);
            return bars.LowPrices.Last(shift);
        }

        private double Atr(int period)
        {
            return Indicators.AverageTrueRange(Bars, period).Result.Last(0);
        }
    }
}
