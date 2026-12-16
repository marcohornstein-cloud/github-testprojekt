# Trade-Journal: OB + Trend + Golden Pocket (15 Min)

Stand: 16.12.2026. Alle Ergebnisse sind Backtests auf Yahoo-Finance-Daten (15 Min, ca. 60 Tage, 23.09.–16.12.2026), 1 Pip Kosten pro Trade, SL zuerst bei gleichzeitigem Treffer. Das TradingView-Feed (FXCM) weicht leicht ab.

## 1. Deine 5 Screenshot-Trades (meine Lesart der Charts, 15 Min)

| # | Paar | Richtung | Entry | SL (Pips) | TP (Pips) | Ergebnis | Kerzenstruktur / Beobachtung |
|---|------|----------|-------|-----------|-----------|----------|------------------------------|
| 1 | EURGBP | Short | 0.84792 | 0.84877 (8,5) | 0.84536 (25,6) | **SL** (im Script-Backtest bestaetigt: 05.10. 16:30, SL) | Abwaertstrend, Signalkerze mit langem oberem Docht ueber dem OB, danach ca. 100 Kerzen seitwaerts ueber Entry, SL gerissen, TP erst spaeter |
| 2 | EURGBP | Long | 0.83697 | 0.83656 (4) | 0.83820 | **SL** (visuell) | EMAs flach/verschlungen, Signalkerze mit kleinem Unterdocht, Kurs fiel sofort durch den SL |
| 3 | EURGBP | Short | 0.83442 | 0.83501 (6) | 0.83265 (18) | **TP** (Script-Backtest bestaetigt: 02.12. 10:00, TP) | Kurs lief zuerst zum TP, kam erst spaeter ueber den SL zurueck |
| 4 | EURGBP | Long | 0.83527 | 0.83472 (5,5) | 0.83693 | **TP** (visuell) | Sehr langer Unterdocht weit unter dem SL (Stop-Run), danach steiler Anstieg, TP in ca. 10 Kerzen |
| 5 | USDCAD | Long | 1.43926 | 1.43793 (13) | ca. 1.44326 | **TP** (visuell) | Spike unter das SL-Niveau, danach bullische Engulfing-Kerze, TP in 10-15 Kerzen |

Unsicher: Ergebnis von 2, 4, 5 ist nur aus dem Bild gelesen, nicht bestaetigt. Trade 3 war visuell nicht eindeutig, der Backtest sagt TP.

## 2. Hypothesen aus den 5 Trades (n=5) und was der Test daraus macht

| Hypothese | Test auf 20 Signalen (EURGBP+USDCAD) | Urteil |
|-----------|--------------------------------------|--------|
| Gewinner haben klaren EMA-Abstand / steile Steigung | Trefferquote bei hohem und niedrigem Abstand je 50 % | **widerlegt** |
| Stop-Run (Docht ueber/unter OB) vor der Signalkerze | 60 % vs. 40 % Treffer, schwacher Effekt | unklar, nicht eingebaut |
| Kleiner Stop (<=1,5 ATR) gewinnt oefter | 75 % im Lernset, aber 0/5 auf AUDUSD, 0/2 auf GBPUSD | **nicht robust, nicht eingebaut** |
| Signalkerze mit grossem Koerper = hinterhergelaufen, verliert | Koerper >= 60 % der Spanne: **0 von 5 Treffern**; auf 4 ungesehenen Paaren 27 % -> 42 % Treffer, Summe R -2,9 -> +15,2 | **bestaetigt, eingebaut** |

## 3. Der Koerper-Filter (neu)

Regel: `abs(close-open) <= 0,6 * (high-low)` der Signalkerze. Eine Kerze mit Docht (Ablehnung) darf Signal sein, eine Kerze ohne Docht nicht.

Schwellen-Test auf allen 80 Signalen (6 Paare, 15 Min, 60 Tage):

| Koerper kleiner als | Trades | Treffer | Summe R |
|---------------------|--------|---------|---------|
| 0,3 | 20 | 60 % | +30,1 |
| 0,5 | 31 | 55 % | +35,0 |
| **0,6 (Standard)** | 41 | 51 % | **+38,1** |
| 0,7 | 47 | 47 % | +35,4 |
| 0,8 | 55 | 40 % | +26,3 |
| kein Filter | 80 | 32 % | +14,2 |

Die Kurve ist glatt und faellt monoton, es ist also keine Zufallsspitze bei genau einem Wert.

## 4. Ehrliche Grenzen

- Nur ca. 60 Tage 15-Min-Daten, 80 Signale insgesamt, viele in Clustern (z. B. 3 Signale in einer Stunde am 07.10.). Das ist kein Beweis.
- EURGBP und EURJPY liefen in diesem Zeitraum in klaren Trends, fast alle Signale waren Shorts. Ein Seitwaertsmarkt ist nicht getestet.
- Ohne Filter liegen die 4 neuen Paare bei 27 % Treffern, das ist etwa Break-even bei CRV 1:3 (25 %). Der Rohansatz hat ohne Filter fast keinen Vorteil.
- Der Filter wurde auf den Daten gefunden, auf denen er getestet wurde, nur die 4 Paare ausser EURGBP/USDCAD waren ungesehen. Echte Pruefung: Vorwaertstest auf kommenden Trades.
- Ergebnisse in R, nicht in Geld. Bei 1 % Risiko auf 10.000 EUR entspricht 1 R etwa 100 EUR (ohne Zinseszins).

## 5. Offen

- Bitte Ergebnisse der Trades 2, 4, 5 bestaetigen.
- Weitere Trades schicken, mindestens 5, auch Verlierer.

## 6. Uhrzeit und Trade-Anzahl (16.12.2026)

Datenbasis: 80 Signale, 6 Paare, 15 Min, 60 Tage. Zeiten in UTC (Deutschland = UTC+1 im Winter, +2 im Sommer).

**Uhrzeit.** Mit Koerper-Filter (41 Trades):

| Zeitfenster (UTC) | Trades | Treffer | R/Trade |
|-------------------|--------|---------|---------|
| 00-06 Asien | 11 | 55 % | +0,83 |
| 06-09 London-Open | 5 | 60 % | +1,37 |
| 09-12 London-Vormittag | 4 | 25 % | -0,08 |
| 12-16 Ueberlappung | 11 | 45 % | +0,76 |
| 16-20 NY-Nachmittag | 3 | 67 % | +1,54 |
| 20-24 Spaet | 7 | 57 % | +1,36 |

Ergebnis: Es gibt **keine feste Uhrzeit**, zu der die guten Trades laufen. Einzelne Stunden haben 1-4 Trades, das ist Zufall. Einzig auffaellig: 09-12 UTC (4 Trades, 1 Treffer) und Montag (6 Trades, 1 Treffer), Freitag 5 von 5. Zu duenn fuer einen Filter, nicht eingebaut. Beobachten.

**Mehr oder weniger Trades?** Summe R ueber alle 6 Paare:

| Variante | Trades | Treffer | Summe R | R/Trade |
|----------|--------|---------|---------|---------|
| Basis ohne Filter | 80 | 32 % | +14,2 | +0,18 |
| **Basis + Koerper-Filter** | **41** | **51 %** | **+38,1** | **+0,93** |
| Impuls >= 1,2 ATR + Filter | 63 | 38 % | +24,8 | +0,39 |
| Impuls >= 1,0 ATR + Filter | 81 | 35 % | +18,1 | +0,22 |
| Golden Pocket 0,5-0,786 + Filter | 51 | 37 % | +7,4 | +0,14 |
| Pivot 3 + Filter | 50 | 38 % | +17,5 | +0,35 |
| Impuls >= 2,0 ATR + Filter | 14 | 50 % | +10,9 | +0,78 |
| CRV 1:2 + Filter | 42 | 52 % | +19,1 | +0,46 |

Ergebnis: Lockerere Regeln bringen mehr Trades, aber weniger Gewinn insgesamt. Strengere (2,0 ATR) bringen zu wenig Trades. Die aktuelle Einstellung (1,5 ATR, 0,618-0,65, CRV 1:3, Koerper-Filter) ist in diesem Test das Optimum. Es ist dieselbe Datenbasis, auf der ich sie gewaehlt habe, also nicht unabhaengig bestaetigt.

## 7. H1 statt 15 Min (16.12.2026)

Behauptung des Nutzers nach einigen Trades: Die Strategie laeuft im 1-Stunden-Chart am besten. Test mit den Python-Regeln, gleiche Parameter, Yahoo-H1-Daten 05.01.-16.12.2026.

| Test | Trades | Treffer | Summe R |
|------|--------|---------|---------|
| H1, 1 Jahr, 8 Paare, ohne Filter | 125 | 23 % | -12,6 |
| H1, 1 Jahr, 8 Paare, Koerper < 0,6 | 64 | 25 % | -1,7 |
| H1, gleiche 60 Tage wie 15m-Test, 6 Paare, mit Filter | 13 | 31 % | +2,0 |
| 15m, 60 Tage, 6 Paare, mit Filter | 41 | 51 % | +38,1 |

Weitere Beobachtungen H1: erste Jahreshaelfte -8,4 R, zweite +6,8 R; Longs +9,8 R, Shorts -11,5 R; EURJPY +7,1 R (13 Trades), EURUSD/AUDUSD/USDCAD negativ. Der Koerper-Filter hilft auf H1 kaum.

Urteil: In meinem Nachbau ist H1 **nicht** besser als 15 Min, eher Break-even. Das widerspricht dem Eindruck des Nutzers. Moegliche Gruende: nur wenige echte Trades, andere Kursdaten (FXCM statt Yahoo), mein Nachbau der Regeln weicht von der Pine-Version ab, andere Paare. Echte Klaerung: TradingView-Strategy-Tester auf H1 laufen lassen und die Zusammenfassung schicken.

## 8. Letzte 30 Trades, 10 Forex-Paare, H1 (16.12.2026)

Paare: EURUSD, GBPUSD, USDJPY, USDCHF, AUDUSD, USDCAD, NZDUSD, EURGBP, EURJPY, GBPJPY. Aktuelle Regeln (Koerper-Filter 0,6, CRV 1:3), Yahoo-H1-Daten, Zeiten UTC, nach Ausstieg sortiert, 1 Pip Kosten (JPY-Paare ab hier korrekt mit 0,01 gerechnet). 1 R = 1 % von 10.000 EUR = 100 EUR, ohne Zinseszins.

| # | Paar | Seite | Einstieg | Preis | SL | TP | Ausstieg | Ergebnis | R |
|---|------|-------|----------|-------|----|----|----------|----------|---|
| 1 | USDCHF | Long | 08.09. 17:00 | 0.80923 | 0.80813 | 0.81260 | 08.09. 21:00 | SL | -1.09 |
| 2 | USDJPY | Short | 14.09. 05:00 | 154.020 | 154.155 | 153.620 | 14.09. 06:00 | SL | -1.07 |
| 3 | EURJPY | Long | 18.09. 17:00 | 179.917 | 179.636 | 180.772 | 21.09. 12:00 | TP | +3.01 |
| 4 | USDJPY | Long | 18.09. 19:00 | 156.679 | 156.403 | 157.494 | 21.09. 14:00 | TP | +2.92 |
| 5 | AUDUSD | Short | 22.09. 05:00 | 0.71230 | 0.71288 | 0.71099 | 22.09. 07:00 | TP | +2.12 |
| 6 | EURJPY | Long | 23.09. 07:00 | 180.154 | 179.702 | 181.511 | 24.09. 00:00 | SL | -1.02 |
| 7 | GBPJPY | Long | 23.09. 07:00 | 210.009 | 209.221 | 212.373 | 24.09. 00:00 | SL | -1.01 |
| 8 | EURJPY | Long | 25.09. 08:00 | 180.064 | 179.632 | 181.375 | 25.09. 09:00 | SL | -1.02 |
| 9 | GBPJPY | Short | 28.09. 03:00 | 208.819 | 209.158 | 207.822 | 28.09. 08:00 | TP | +2.91 |
| 10 | GBPUSD | Short | 05.10. 10:00 | 1.32268 | 1.32529 | 1.31548 | 06.10. 11:00 | SL | -1.04 |
| 11 | NZDUSD | Short | 12.10. 02:00 | 0.56155 | 0.56199 | 0.56021 | 12.10. 08:00 | TP | +2.77 |
| 12 | EURUSD | Short | 15.10. 01:00 | 1.12007 | 1.12041 | 1.11805 | 15.10. 01:00 | SL | -1.29 |
| 13 | EURGBP | Short | 19.10. 22:00 | 0.84246 | 0.84293 | 0.84096 | 20.10. 06:00 | TP | +2.96 |
| 14 | USDJPY | Long | 06.10. 02:00 | 157.894 | 157.383 | 159.410 | 22.10. 05:00 | SL | -1.02 |
| 15 | USDCAD | Short | 23.10. 18:00 | 1.39991 | 1.40123 | 1.39471 | 23.10. 20:00 | SL | -1.08 |
| 16 | USDJPY | Short | 23.10. 18:00 | 156.876 | 157.030 | 156.442 | 26.10. 00:00 | SL | -1.06 |
| 17 | USDCAD | Short | 23.10. 21:00 | 1.40040 | 1.40122 | 1.39715 | 26.10. 00:00 | SL | -1.12 |
| 18 | USDCAD | Short | 26.10. 03:00 | 1.40032 | 1.40117 | 1.39769 | 26.10. 06:00 | SL | -1.12 |
| 19 | GBPUSD | Long | 23.10. 10:00 | 1.33801 | 1.33533 | 1.34617 | 26.10. 08:00 | SL | -1.04 |
| 20 | USDJPY | Short | 30.10. 17:00 | 157.413 | 157.920 | 155.919 | 02.11. 02:00 | SL | -1.02 |
| 21 | EURJPY | Short | 29.10. 22:00 | 176.218 | 176.856 | 174.080 | 02.11. 08:00 | SL | -1.02 |
| 22 | GBPJPY | Long | 30.10. 16:00 | 210.951 | 210.020 | 213.705 | 04.11. 09:00 | TP | +2.95 |
| 23 | GBPJPY | Long | 06.11. 10:00 | 211.934 | 211.531 | 213.032 | 06.11. 13:00 | SL | -1.02 |
| 24 | GBPUSD | Short | 12.11. 09:00 | 1.32712 | 1.32837 | 1.32332 | 12.11. 15:00 | TP | +2.98 |
| 25 | EURJPY | Short | 13.11. 07:00 | 176.834 | 177.179 | 175.766 | 16.11. 05:00 | TP | +3.06 |
| 26 | USDCHF | Short | 26.11. 11:00 | 0.83312 | 0.83511 | 0.82710 | 27.11. 01:00 | SL | -1.05 |
| 27 | USDJPY | Short | 26.11. 04:00 | 159.154 | 159.423 | 158.340 | 27.11. 08:00 | SL | -1.04 |
| 28 | USDCHF | Short | 27.11. 06:00 | 0.83404 | 0.83504 | 0.83091 | 27.11. 08:00 | SL | -1.10 |
| 29 | EURJPY | Short | 25.11. 23:00 | 174.609 | 175.003 | 173.536 | 30.11. 16:00 | TP | +2.70 |
| 30 | EURGBP | Long | 16.12. 16:00 | 0.83855 | 0.83757 | 0.84149 | 16.12. 16:00 | SL | -1.10 |

Summe: 30 Trades, 10 Treffer (33 %), +7,03 R = +7,0 % auf 10.000 EUR. Ueber das ganze Jahr (79 Trades, 10 Paare): 23 % Treffer, -11,4 R = -11,4 %. Die letzten 30 sind also besser als das Jahr, EURJPY (+5,7 R) und GBPJPY (+3,8 R) tragen sie.
Trade 30 (EURGBP 16.12.) schliesst in derselben Stunde wie der Einstieg, das ist die letzte, noch laufende Kerze der Daten und nicht belastbar.

## 9. Ergebnis pro Markt, letzte 30 Trades, H1 (16.12.2026)

Yahoo-H1-Daten ca. Maerz 2024 bis 16.12.2026, 1 R = 1 % von 10.000 EUR, ohne Zinseszins, 1 Pip Kosten.

| Markt | Mit Filter (aktuelle Strategie) | Ohne Filter |
|-------|--------------------------------|-------------|
| EURUSD | 18 Trades, -7,6 % | 30 Trades, -7,8 % |
| GBPUSD | 17 Trades, -6,4 % | 30 Trades, -15,7 % |
| USDJPY | 29 Trades, +0,1 % | 30 Trades, +11,2 % |
| USDCHF | 26 Trades, -15,8 % | 30 Trades, -27,9 % |
| AUDUSD | 21 Trades, -3,4 % | 30 Trades, +5,8 % |
| USDCAD | 30 Trades, -15,1 % | 30 Trades, -11,6 % |
| NZDUSD | 28 Trades, -9,2 % | 30 Trades, -0,2 % |
| EURGBP | 24 Trades, -1,7 % | 30 Trades, +0,2 % |
| EURJPY | 28 Trades, -0,7 % | 30 Trades, -10,7 % |
| GBPJPY | 21 Trades, +2,7 % | 30 Trades, -6,4 % |
| Summe | 242 Trades, -57,0 % (Schnitt -5,7 %) | 300 Trades, -63,0 % (Schnitt -6,3 %) |

Mit Filter haben nicht alle Paare 30 Trades im Datensatz (17-30). Die Trefferquote liegt bei 12-29 %, Break-even bei CRV 1:3 waere 25 %.

## 10. Warum USDJPY so viel Plus gemacht hat, und neue Anpassung (16.12.2026)

Daten: H1, ca. Maerz 2024 bis 16.12.2026, 10 Paare, ohne Filter 496 Trades.

**USDJPY, letzte 30 Trades (ohne Filter): +11,2 R, 10 Treffer.**
- Longs: 14 Trades, 50 % Treffer, +13,7 R. Shorts: 16 Trades, 19 % Treffer, -2,5 R.
- Die anderen 9 Paare: Longs -0,10 R/Trade, Shorts -0,18 R/Trade, beide verlieren.
- Kerzen: Gewinner und Verlierer unterscheiden sich kaum (Docht 0,33 vs 0,21 bei USDJPY, bei den anderen Paaren 0,23 vs 0,23; Koerper 0,47 vs 0,51). Kein uebertragbares Kerzenmuster.
- Uhrzeit: Gewinner bei 01, 01, 03, 06, 08, 13, 14, 18, 20, 20 Uhr UTC, also keine feste Zeit.
- Schluss: Der Gewinn kam aus Long-Trades in einem steigenden Markt, also aus der Richtung des Grosstrends, nicht aus Kerze oder Uhrzeit.

**Anpassung:** Long nur ueber, Short nur unter einer langen EMA (H1: 4800 Kerzen, ca. Tages-EMA200). Koerper-Filter standardmaessig aus.

**Test (alle 10 Paare, H1, ca. 2,7 Jahre, 1 R = 1 %):**

| Variante | Trades | Treffer | Summe R | 1. Haelfte | 2. Haelfte |
|----------|--------|---------|---------|------------|------------|
| Basis | 496 | 24 % | -48,2 | +4,6 | -52,7 |
| Koerper < 0,6 | 311 | 20 % | -78,0 | -21,5 | -56,5 |
| Grosstrend EMA 600 | 407 | 24 % | -29,4 | +3,5 | -32,9 |
| Grosstrend EMA 1200 | 343 | 23 % | -36,4 | -7,2 | -29,2 |
| Grosstrend EMA 2400 | 313 | 25 % | -16,5 | +0,1 | -16,6 |
| **Grosstrend EMA 4800** | **300** | **25 %** | **-7,0** | **+2,3** | **-9,3** |
| EMA 2400, CRV 1:2 | 328 | 34 % | -8,3 | +13,4 | -21,7 |
| EMA 2400, CRV 1:1,5 | 340 | 41 % | -7,2 | +8,0 | -15,2 |

Letzte 30 Trades pro Markt mit neuer Einstellung (EMA 4800): EURUSD -4,8 %, GBPUSD -15,9 %, USDJPY +5,4 %, USDCHF -12,3 %, AUDUSD -9,3 %, USDCAD -0,9 %, NZDUSD +17,4 %, EURGBP +4,3 %, EURJPY +5,3 %, GBPJPY -2,1 %. Schnitt -1,3 % (vorher -6,3 %).

**Urteil:** Der Grosstrend-Filter halbiert bis viertelt die Verluste ueber alle Varianten, macht die Strategie auf H1 aber nicht profitabel (Break-even, in der 2. Haelfte weiter negativ). Der Koerper-Filter von 15m ist auf H1 schaedlich. Kein Beleg fuer einen echten Vorteil.
