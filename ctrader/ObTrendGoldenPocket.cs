using System;
using System.Globalization;
using cAlgo.API;
using cAlgo.API.Indicators;

// Orderblock + Trend + Golden Pocket (5-Min, EUR/USD) - cBot fuer cTrader
// Nachbau der Strategie aus dem TikTok-Video von @trades.mika (siehe tradingview/*.pine).
// Die Regeln fuer "Orderblock" und "Trend" sind im Video nicht definiert; die Definitionen
// hier sind meine Interpretation und ueber die Parameter anpassbar.
namespace cAlgo.Robots
{
    [Robot(AccessRights = AccessRights.None, TimeZone = TimeZones.UTC)]
    public class ObTrendGoldenPocket : Robot
    {
        [Parameter("CRV (Reward : Risk)", DefaultValue = 3.0, MinValue = 0.5, Step = 0.5)]
        public double RewardRisk { get; set; }

        [Parameter("Volumen (Einheiten, 20000 = 0,2 Lot)", DefaultValue = 20000, MinValue = 1000, Step = 1000)]
        public double Units { get; set; }

        [Parameter("EMA schnell", DefaultValue = 50, MinValue = 2)]
        public int EmaFastPeriod { get; set; }

        [Parameter("EMA langsam", DefaultValue = 200, MinValue = 2)]
        public int EmaSlowPeriod { get; set; }

        [Parameter("Swing-Pivot Laenge", DefaultValue = 5, MinValue = 2)]
        public int PivotLen { get; set; }

        [Parameter("Golden Pocket von", DefaultValue = 0.618, MinValue = 0.1, MaxValue = 0.95, Step = 0.001)]
        public double GpFrom { get; set; }

        [Parameter("Golden Pocket bis", DefaultValue = 0.65, MinValue = 0.1, MaxValue = 0.95, Step = 0.001)]
        public double GpTo { get; set; }

        [Parameter("Impuls-Kerze: Koerper >= x ATR", DefaultValue = 1.5, MinValue = 0.1, Step = 0.1)]
        public double ImpulseMult { get; set; }

        [Parameter("Orderblock: Rueckblick (Kerzen)", DefaultValue = 10, MinValue = 2)]
        public int ObLookback { get; set; }

        [Parameter("ATR Periode", DefaultValue = 14, MinValue = 1)]
        public int AtrPeriod { get; set; }

        [Parameter("SL-Puffer (x ATR)", DefaultValue = 0.25, MinValue = 0, Step = 0.05)]
        public double SlBufferAtr { get; set; }

        [Parameter("Max. Risiko (x ATR)", DefaultValue = 4.0, MinValue = 0.5, Step = 0.5)]
        public double MaxRiskAtr { get; set; }

        [Parameter("Max. 1 Trade pro Woche", DefaultValue = true)]
        public bool OneTradePerWeek { get; set; }

        private const string Label = "OB-GP";

        private ExponentialMovingAverage _emaFast;
        private ExponentialMovingAverage _emaSlow;
        private AverageTrueRange _atr;

        private double _lastPH = double.NaN, _lastPL = double.NaN;
        private int _phBar = -1, _plBar = -1;
        private double _obBullHi = double.NaN, _obBullLo = double.NaN;
        private double _obBearHi = double.NaN, _obBearLo = double.NaN;
        private int _lastTradeWeek = -1;

        protected override void OnStart()
        {
            _emaFast = Indicators.ExponentialMovingAverage(Bars.ClosePrices, EmaFastPeriod);
            _emaSlow = Indicators.ExponentialMovingAverage(Bars.ClosePrices, EmaSlowPeriod);
            _atr = Indicators.AverageTrueRange(AtrPeriod, MovingAverageType.Simple);
        }

        // OnBar laeuft beim Oeffnen einer neuen Kerze; die gerade geschlossene Kerze hat Index Count - 2.
        protected override void OnBar()
        {
            int idx = Bars.Count - 2;
            int minBars = Math.Max(EmaSlowPeriod, ObLookback + 5) + 2 * PivotLen + 5;
            if (idx < minBars)
                return;

            double atr = _atr.Result[idx];
            double close = Bars.ClosePrices[idx];
            double open = Bars.OpenPrices[idx];
            double high = Bars.HighPrices[idx];
            double low = Bars.LowPrices[idx];

            UpdatePivots(idx);
            UpdateOrderblocks(idx, atr);

            if (Positions.Find(Label, SymbolName) != null)
                return;

            bool trendUp = _emaFast.Result[idx] > _emaSlow.Result[idx] && close > _emaSlow.Result[idx];
            bool trendDn = _emaFast.Result[idx] < _emaSlow.Result[idx] && close < _emaSlow.Result[idx];

            if (double.IsNaN(_lastPH) || double.IsNaN(_lastPL) || _lastPH <= _lastPL)
                return;

            int weekKey = ISOWeek.GetYear(Server.Time) * 100 + ISOWeek.GetWeekOfYear(Server.Time);
            if (OneTradePerWeek && weekKey == _lastTradeWeek)
                return;

            double range = _lastPH - _lastPL;
            bool legUp = _phBar > _plBar;
            bool legDn = _plBar > _phBar;

            // Long: Ruecksetzer von PH nach unten
            double gpLongTop = _lastPH - GpFrom * range;
            double gpLongBot = _lastPH - GpTo * range;
            // Short: Ruecksetzer von PL nach oben
            double gpShortBot = _lastPL + GpFrom * range;
            double gpShortTop = _lastPL + GpTo * range;

            bool longTouch = !double.IsNaN(_obBullHi)
                && low <= _obBullHi && high >= _obBullLo
                && low <= gpLongTop && high >= gpLongBot;
            bool shortTouch = !double.IsNaN(_obBearHi)
                && high >= _obBearLo && low <= _obBearHi
                && high >= gpShortBot && low <= gpShortTop;

            if (trendUp && legUp && longTouch && close > open)
            {
                double sl = _obBullLo - SlBufferAtr * atr;
                double risk = Symbol.Ask - sl;
                if (risk > 0 && risk <= MaxRiskAtr * atr)
                    Open(TradeType.Buy, risk, weekKey);
            }
            else if (trendDn && legDn && shortTouch && close < open)
            {
                double sl = _obBearHi + SlBufferAtr * atr;
                double risk = sl - Symbol.Bid;
                if (risk > 0 && risk <= MaxRiskAtr * atr)
                    Open(TradeType.Sell, risk, weekKey);
            }
        }

        private void Open(TradeType type, double riskPrice, int weekKey)
        {
            double slPips = riskPrice / Symbol.PipSize;
            double tpPips = slPips * RewardRisk;
            double volume = Symbol.NormalizeVolumeInUnits(Units, RoundingMode.Down);

            var result = ExecuteMarketOrder(type, SymbolName, volume, Label, slPips, tpPips);
            if (result.IsSuccessful)
                _lastTradeWeek = weekKey;
            else
                Print("Order fehlgeschlagen: {0}", result.Error);
        }

        // Swing-Hoch/-Tief: Kerze mit PivotLen Kerzen links und rechts, die alle niedriger/hoeher sind.
        private void UpdatePivots(int idx)
        {
            int p = idx - PivotLen;
            if (p - PivotLen < 0)
                return;

            bool isHigh = true, isLow = true;
            for (int i = p - PivotLen; i <= p + PivotLen; i++)
            {
                if (i == p) continue;
                if (Bars.HighPrices[i] >= Bars.HighPrices[p]) isHigh = false;
                if (Bars.LowPrices[i] <= Bars.LowPrices[p]) isLow = false;
            }
            if (isHigh) { _lastPH = Bars.HighPrices[p]; _phBar = p; }
            if (isLow) { _lastPL = Bars.LowPrices[p]; _plBar = p; }
        }

        // Bullischer OB: letzte bearische Kerze vor einem bullischen Impuls, der das 5-Kerzen-Hoch bricht.
        // Baerischer OB: umgekehrt. Ungueltig, sobald eine Kerze schliessend durch die Zone geht.
        private void UpdateOrderblocks(int idx, double atr)
        {
            double close = Bars.ClosePrices[idx];
            double open = Bars.OpenPrices[idx];
            double body = Math.Abs(close - open);

            double hh = double.MinValue, ll = double.MaxValue;
            for (int i = 1; i <= 5; i++)
            {
                hh = Math.Max(hh, Bars.HighPrices[idx - i]);
                ll = Math.Min(ll, Bars.LowPrices[idx - i]);
            }

            bool bullImpulse = close > open && body >= ImpulseMult * atr && close > hh;
            bool bearImpulse = close < open && body >= ImpulseMult * atr && close < ll;

            if (bullImpulse)
            {
                for (int i = 1; i <= ObLookback; i++)
                {
                    if (Bars.ClosePrices[idx - i] < Bars.OpenPrices[idx - i])
                    {
                        _obBullHi = Bars.HighPrices[idx - i];
                        _obBullLo = Bars.LowPrices[idx - i];
                        break;
                    }
                }
            }
            if (bearImpulse)
            {
                for (int i = 1; i <= ObLookback; i++)
                {
                    if (Bars.ClosePrices[idx - i] > Bars.OpenPrices[idx - i])
                    {
                        _obBearHi = Bars.HighPrices[idx - i];
                        _obBearLo = Bars.LowPrices[idx - i];
                        break;
                    }
                }
            }

            if (!double.IsNaN(_obBullLo) && close < _obBullLo)
                _obBullHi = _obBullLo = double.NaN;
            if (!double.IsNaN(_obBearHi) && close > _obBearHi)
                _obBearHi = _obBearLo = double.NaN;
        }
    }
}
