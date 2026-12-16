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

## 11. Fuenf Durchgaenge: Analyse, Anpassung, Neutest (16.12.2026)

Vorgehen: Daten H1, 10 Paare, ca. Maerz 2024 bis 16.12.2026. Muster werden nur auf dem **Train-Teil (bis 31.12.2025)** gesucht, eine Aenderung wird nur uebernommen, wenn der **Holdout (2026)** nicht schlechter wird. 1 R = 1 % von 10.000 EUR, 1 Pip Kosten.

| Durchgang | Bester Markt (Train) | Gefundene Aenderung | Train | Holdout 2026 | Entscheidung |
|-----------|----------------------|---------------------|-------|--------------|--------------|
| 1 | USDJPY | Keine Trades 12-20 UTC (dort 9-17 % Treffer, -0,55 R/Trade) | -16,0 -> +21,7 | +9,0 -> +15,4 | uebernommen |
| 2 | USDJPY | Zusaetzlich 05-08 UTC sperren | +21,7 -> +32,4 | +15,4 -> +12,0 | **verworfen** (Ueberanpassung) |
| 3 | USDJPY | Min-Stopp 1,24 ATR (kleine Stopps wurden oft ausgestoppt) | +21,7 -> +34,3 | +15,4 -> +19,7 | uebernommen |
| 4 | USDJPY | Parameter-Sweep, Train-Sieger Impuls 1,2 ATR | +34,3 -> +53,6 | +19,7 -> +5,4 | **verworfen** |
| 5 | USDJPY | Parameter-Sweep, Train-Sieger Grosstrend EMA 2400 | +34,3 -> +44,3 | +19,7 -> +19,0 | **verworfen** |

Learning aus dem NZDUSD-Chart (letzte 30 Trades +17,4 R): Dort lag die Staerke bei Shorts (+13,5 R) und 00-07 UTC (50 % Treffer), bei den anderen Paaren war es umgekehrt (Shorts -25 R). Das Seiten-Muster ist **nicht** uebertragbar, das Uhrzeit-Muster schon: ueber die anderen 9 Maerkte 38 % Treffer bei 00-07 UTC, nur 10 % bei 13-17 UTC (72 Trades, -46,6 R). Zufallscheck: dass der beste von 10 Maerkten 12+ von 30 Treffern hat, passiert bei reinem Zufall in ca. 41 % der Faelle, NZDUSD allein beweist also nichts.

### Vergleich aller Tests auf derselben Datenbasis

| Version | Trades | Treffer | Summe R gesamt | Train | Holdout 2026 | Max-Drawdown |
|---------|--------|---------|----------------|-------|--------------|--------------|
| T1 Original (kein Filter) | 496 | 24 % | -48,2 | -30,6 | -17,6 | 88,5 R |
| T2 Koerper-Filter 0,6 (15m-Lernen) | 311 | 20 % | -78,0 | -61,8 | -16,1 | 89,6 R |
| T3 Grosstrend EMA 600 | 407 | 24 % | -29,4 | -25,8 | -3,6 | 74,3 R |
| T4 Grosstrend EMA 1200 | 343 | 23 % | -36,4 | -30,2 | -6,2 | 76,5 R |
| T5 Grosstrend EMA 2400 | 313 | 25 % | -16,5 | -17,3 | +0,8 | 56,6 R |
| T6 Grosstrend EMA 4800 (Stand vor /goal) | 300 | 25 % | -7,0 | -16,0 | +9,0 | 45,7 R |
| T7 T6 + CRV 1:2 | 315 | 35 % | +5,5 | -3,7 | +9,2 | 39,3 R |
| T8 T6 + CRV 1:1,5 | 326 | 43 % | +7,5 | +2,2 | +5,3 | 29,0 R |
| V1 + Zeitsperre 12-20 UTC | 204 | 30 % | +37,1 | +21,7 | +15,4 | 18,0 R |
| V2 (verworfen) + Sperre 05-08 | 159 | 33 % | +44,5 | +32,4 | +12,0 | 18,5 R |
| **V3 FINAL: + Min-Stopp 1,24 ATR** | **173** | **34 %** | **+54,0** | **+34,3** | **+19,7** | **11,8 R** |
| V3 mit Min-Stopp 1,2 / 1,3 / 1,5 | 180 / 171 / 160 | 33 % | +50,8 / +52,1 / +46,6 | +32,3 / +32,4 / +30,6 | +18,6 / +19,7 / +16,0 | 12,8 / 10,7 / 14,5 R |
| V3 ohne Grosstrend-Filter | 280 | 29 % | +36,5 | +32,5 | +4,0 | 22,1 R |
| V3 + CRV 1:2 | 178 | 45 % | +56,1 | +31,2 | +25,0 | 11,2 R |

Der Min-Stopp ist unempfindlich (1,2 bis 1,5 alle positiv), der Grosstrend-Filter traegt den Holdout (ohne ihn nur +4,0 R in 2026).

### Finale Strategie V3 und bester Markt

Regeln: bisherige OB + Trend + Golden Pocket, Grosstrend-EMA 4800 (H1), keine neuen Trades 12:00-19:59 UTC, Stopp mindestens 1,25 ATR, CRV 1:3.

| Markt | Train | Holdout 2026 | Gesamt | Summe R |
|-------|-------|--------------|--------|---------|
| **USDJPY** | 15 Tr, +12,7 | 7 Tr, +8,9 | 22 Tr, 50 % | **+21,5 (= +21,5 %)** |
| EURJPY | 13 Tr, +2,7 | 7 Tr, +8,9 | 20 Tr, 40 % | +11,6 |
| NZDUSD | 11 Tr, +3,9 | 6 Tr, +6,6 | 17 Tr, 41 % | +10,5 |
| USDCAD | 9 Tr, +6,9 | 1 Tr, -1,0 | 10 Tr | +5,9 |
| EURUSD | 11 Tr, +0,1 | 4 Tr, +4,2 | 15 Tr | +4,3 |
| AUDUSD | 14 Tr, +5,0 | 9 Tr, -1,7 | 23 Tr | +3,4 |
| USDCHF | 10 Tr, +5,4 | 2 Tr, -2,1 | 12 Tr | +3,3 |
| EURGBP | 12 Tr, +3,8 | 8 Tr, -0,6 | 20 Tr | +3,2 |
| GBPJPY | 12 Tr, -4,2 | 8 Tr, +3,9 | 20 Tr | -0,3 |
| GBPUSD | 7 Tr, -2,1 | 7 Tr, -7,3 | 14 Tr | -9,3 |

USDJPY war schon im Train der beste Markt und ist es im Holdout (zusammen mit EURJPY) weiterhin. Pro Markt sind es aber nur 1-9 Trades im Holdout, die Reihenfolge ist also unsicher. Ein Markt hat weniger als 30 Trades in 2,7 Jahren.

### Grenzen
- Zwei Regeln (Zeit, Min-Stopp) auf 173 Trades. Die Zeitsperre kommt aus dem Train und hat sich 2026 bestaetigt, der Min-Stopp wurde mit dem Holdout als Pruefstein uebernommen (der Holdout ist damit nicht mehr voellig ungesehen).
- Yahoo-Daten, Python-Nachbau, keine TradingView-Pruefung. 12-20 UTC ist die US-Handelszeit inkl. Datenveroeffentlichungen, plausibel, aber nur beobachtet.
- Alle Ergebnisse in R, 1 Pip Kosten, kein Zinseszins.

## 12. Runde 2: zehn neue Paare, fuenf weitere Durchgaenge (16.12.2026)

Neu: zehn bisher nie angesehene Paare (EURAUD, EURCAD, EURCHF, EURNZD, AUDJPY, CADJPY, NZDJPY, CHFJPY, GBPAUD, GBPCHF) als Gegenprobe, dazu Break-even- und Zeit-Stopp-Ausstieg im Test. Suche auf allen 20 Paaren bis 31.12.2025, Pruefung auf 2026 (Annahme nur, wenn 2026 insgesamt und auf den neuen Paaren nicht schlechter wird).

**Gegenprobe V3 (Stand Runde 1) auf den 10 neuen Paaren, ganzer Zeitraum:** 156 Trades, 23 % Treffer, -17,3 R (Original: -49,2 R, nur Grosstrend: -31,6 R). Der Gewinn von +54 R auf den alten Paaren war also zu einem guten Teil Anpassung. GBPCHF allein -16,7 R (1 Treffer in 20), ohne GBPCHF etwa Break-even.

| Durchgang | Kandidat (Train, 20 Paare) | Ergebnis |
|-----------|---------------------------|----------|
| 1 | Anlauf der letzten 10 Kerzen < 0,94 ATR (sonst sperren), Train +5,9 -> +14,5 | 2026 +30,8 -> +15,2, **verworfen** |
| 2, 3 | keine Regel erfuellt die Bedingungen (konsistent in beiden Train-Haelften und im besten Markt) | keine Aenderung |
| 4 | Parameter-Sweep, Train-Sieger Impuls 1,2 ATR (+46,9 R, aber doppelt so viele Trades) | 2026 +30,8 -> +9,0, **verworfen** |
| 5 | Parameter-Sweep, Train-Sieger Break-even bei 1R (+23,2 R) | 2026 gesamt +23,6, auf den neuen Paaren -0,7 statt +11,0, **verworfen** |

### Vergleich auf 20 Paaren, H1, ca. 2,7 Jahre (Summe R)

| Version | Trades | Treffer | Gesamt | Max-Drawdown | 2024 | 2025 | 2026 |
|---------|--------|---------|--------|--------------|------|------|------|
| Original | 904 | 23 % | -97,4 | 144,1 R | +4,7 | -109,1 | +7,0 |
| nur Grosstrend EMA 4800 | 552 | 24 % | -38,6 | 93,7 R | -8,6 | -69,3 | +39,3 |
| **V3 (Grosstrend + Zeitsperre + Min-Stopp)** | 329 | 29 % | **+36,7** | 26,1 R | +28,1 | -22,1 | +30,8 |
| V3 + Break-even bei 1R | 350 | 21 % | +46,8 | **14,6 R** | +28,8 | **-5,5** | +23,6 |
| V3 + CRV 1:2 | 337 | 37 % | +30,1 | 23,8 R | +23,4 | -21,4 | +28,1 |

Learning: **2025 war fuer alle Versionen das Problemjahr** (Original -109 R). V3 begrenzt den Schaden, Break-even begrenzt ihn weiter (Drawdown 26 -> 14,6 R, 2025 -22 -> -5,5 R), kostet aber einen Teil des Gewinns 2026. Break-even ist als optionaler Input (beR) im Script, Standard aus.

### Bester Markt V3 auf 20 Paaren (Summe R)
USDJPY +21,5 (22 Trades), EURJPY +11,6, NZDUSD +10,5, NZDJPY +8,6 (neues Paar, 11 Trades), USDCAD +5,9; schwach: GBPCHF -16,7, GBPUSD -9,3, EURCHF -6,4.

### Fazit Runde 2
Es wurde keine weitere Regel uebernommen. Die Strategie V3 ist nach 10 weiteren Paaren ein Verlustbegrenzer mit leicht positivem Ergebnis (+36,7 R in 2,7 Jahren auf 329 Trades, davon fast alles in 2024 und 2026), kein belegter Gewinnbringer.

## 13. Ziel 10 % pro Monat: Realitaetscheck (16.12.2026)

Basis: V3 und Varianten auf 20 Paaren, H1, 33 Monate, 1 % Risiko pro Trade (1 R = 1 %), ohne Zinseszins.

| Variante | Trades/Monat | Mittel R/Monat | Median | Monate >= 10 % | schlechtester Monat | Max-Drawdown | Risiko/Trade fuer 10 %/Monat | Drawdown dann |
|----------|--------------|----------------|--------|----------------|---------------------|--------------|------------------------------|---------------|
| V3 | 10,0 | +1,11 | +0,30 | 2 von 33 | -8,2 | 26,1 R | 9,0 % | ca. 235 % |
| V3 + Break-even 1R | 10,6 | +1,42 | +0,36 | 2 von 33 | -8,5 | 14,6 R | 7,1 % | ca. 103 % |
| V3 + CRV 1:2 | 10,2 | +0,91 | -0,17 | 0 von 33 | -9,4 | 23,8 R | 11,0 % | ca. 261 % |
| V3, Impuls 1,2 ATR | 17,6 | +1,69 | -1,05 | 7 von 33 | -12,6 | 49,4 R | 5,9 % | ca. 292 % |

Ergebnis: Die Strategie macht im Mittel rund 1-1,7 % pro Monat bei 1 % Risiko, der typische Monat liegt nahe 0. 10 % pro Monat im Schnitt wuerden 6-11 % Risiko pro Trade verlangen, der historische Drawdown waere dann 100-290 % des Kontos (Totalverlust). Ein Parameter-Satz, der im Backtest 10 % pro Monat schafft, waere angepasst, nicht belegt. Es wurde deshalb keine weitere Anpassung vorgenommen.

## 14. V4: 15-Minuten-Einstieg, deutsche Zeit, Arbeitszeit-Sperre (16.12.2026)

Annahme Arbeitszeit: Mo-Fr 08:00-17:00 deutsche Zeit (vom Nutzer nicht genauer genannt, als Input aenderbar). Zeiten = Einstiegszeit in Europe/Berlin (Sommer-/Winterzeit automatisch).

**Volumen:** Yahoo liefert fuer Forex kein Volumen (alle Werte 0). Als Ersatz die mittlere 15m-Kerzenspanne pro deutscher Stunde (28 Paare, 60 Tage, Durchschnitt = 1,00): Spitze 14-17 Uhr (1,30-1,35), danach 09 Uhr (1,20), 08-10 und 13 Uhr ueber 1,0, Tief 19-22 Uhr (0,72-0,83). Die 23-Uhr-Spitze (1,49) ist der taegliche Rollover (duenne Liquiditaet, weite Spreads), kein echtes Volumen. Meistgehandeltes Paar: EUR/USD laut BIS-Erhebung 2022.

**H1, 2,7 Jahre, 28 Paare, Grosstrend + Min-Stopp, ohne Zeitsperre:** 613 Trades, 24 % Treffer, -43,7 R, 18,6 Trades/Monat. Nach Einstiegsstunde (deutsche Zeit): 00-02 +9,9 R, 05-08 +10,1 R, 08-10 +22,0 R; 10-14 -16,9 R, 14-17 -26,5 R, 17-20 -29,6 R, 20-24 -15,2 R. Schlechteste Einzelstunden 15 Uhr (-53 R) und 17 Uhr (-33 R). Arbeitszeit 08-17: Trades in der Arbeitszeit -21,3 R (296), ausserhalb -22,4 R (317). Die Sperre kostet erwartungsgemaess nichts, halbiert aber die Trade-Zahl. Die 17-24-Uhr-Abendstunden sind negativ, 00-10 Uhr ist die beste Zone.

**15m, 28 Paare, 60 Tage (nur ca. 1,9 Monate!), H1-EMA4800-Trend, Impuls 1,5 ATR, Pivot 5:**

| Szenario | Trades | Treffer | Summe R | Trades/Monat | Drawdown |
|----------|--------|---------|---------|--------------|----------|
| kein Zeitfilter | 187 | 31 % | +23,6 | 98 | 23,5 R |
| **Arbeitszeit 08-17 gesperrt (V4)** | 115 | 26 % | -9,6 | 60 | 19,4 R |
| nur 00-08 Uhr | 70 | 29 % | +1,3 | 37 | 14,1 R |
| nur 00-10 Uhr | 92 | 29 % | +3,5 | 48 | 19,9 R |
| 00-10 Uhr + Min-Stopp 1,24 | 78 | 28 % | +0,4 | 41 | 22,3 R |

Andere Varianten (Impuls 1,2 oder Pivot 8) waren schlechter (bis -53 R). Auf 15m liegen die Gewinne in diesen 60 Tagen in der Arbeitszeit (+33 R), auf H1 in 2,7 Jahren nicht. Ein Zeitraum von 2 Monaten ist zu kurz, die Aussagen widersprechen sich, also ist nichts belegt.

**20 Trades im Monat:** Ueber 28 Paare ca. 60 Trades im Monat, ca. 2,2 pro Paar. 20 Trades im Monat brauchen also ca. 9-10 Paare. Die 10 Standardpaare allein: 30 Trades im Monat, +8,1 R in den 60 Tagen.

Bester Markt in V4-Konfig (60 Tage, wenige Trades): NZDJPY +9,5 R (6 Trades), EURGBP +8,1 R (10), AUDCAD +5,2 R (3); schwach CHFJPY -5,4 R (14), NZDCHF -8,0 R (5).

Code: `tradingview/ob_gp_15m_arbeitszeit.pine`.

## 15. AUDUSD-Screenshots (Okt./Nov.), Fehlerkorrektur und V5 (16.12.2026)

- **Fehler gefunden:** In V1–V4 konnte das Signal auf der Impulskerze selbst kommen (OB wird in derselben Kerze gesetzt und berührt). Mit Abstand ≥ 3 Kerzen: H1 28 Paare (V3-Regeln) +19,9 R → +33,2 R, DD 36 → 23; 15m DD 23 → 15.
- **Screenshot-Trades** (Details in `neuer_chat_skript.md`, Abschnitt 6): Nov. 19.11. Short TP (Signal auf Impulskerze, 1,2 Pips vor SL), 24.11. Short SL (alter OB, SL 2 Pips unter EMA 200, Stop-Run, danach TP-Niveau). Okt. 13.10. Long SL (Impulskerze, SL auf EMA 50, wohl Rollover-Spitze um 23 Uhr, in Yahoo-Daten TP), 15.10. Short TP (Riesen-Impulskerze), 15./16.10. drei Shorts SL (Kurs schon 110 Pips gefallen, Seitwärtsband, SL direkt unter EMA 50, Mehrfach-Einstieg).
- **Mustertest** (19 Merkmale, H1-Lern / H1-2026 / 15m): Stabil ist nur „17–21 Uhr meiden" (H1 −51,6 R). SL an EMA, kleiner Stopp, Riesen-Impuls, OB-Alter, Pause nach SL: nicht stabil.
- **Deine Zeit:** Abends 17–22 Uhr ist das schlechteste Fenster (H1 −42,1 R). Nachts 22–08 Uhr: H1 +12,1 R, 15m +8,9 R, aber nur mit Automat/Alarm. Im Lern-Zeitraum 2024–2025 sind alle Nachtfenster ±0.
- **Durchschnittskerze im Anstieg** (15m, 28 Paare): Impulskerze 16,3 Pips Körper (2,2 ATR), Anstieg ca. 6 Kerzen à 11,4 Pips Spanne, gesamt 32,8 Pips.
- **V5:** Abstand 3 Kerzen, Handelsfenster 22–08 Uhr, 1 % Risiko pro Trade, eigene Ergebnis-Anzeige, optional OB-Alter, Pause nach SL, Break-even.

## 16. Neuer Ansatz: jeden Tag die 15:30-Kerze (16.12.2026)

- **Volumen-Ersatz** (mittlere 15-min-Spanne, Mo–Fr, 28 Paare, Mittel = 1,00): 14:30 Uhr 1,64 (US-Daten), **15:30 Uhr 1,45** (US-Börsenstart), 15:45/16:00 1,44, 16:45 1,43, 09:00 1,27. Die Spitze um 23:00 ist der Rollover (Spread), kein Volumen. Meistgehandeltes Paar: EUR/USD.
- **Test 15:30-Kerze** (15m, 60 Tage, Kosten 1 Pip, Ausstieg spätestens 22:00):
  - Ausbruch, SL andere Seite, CRV 2: 10 Majors −26,4 R (−0,04 pro Trade). Ohne Kosten +60,4 R. Die Kosten fressen den kleinen Vorteil.
  - Pro Paar: EURUSD +4,8 R, GBPUSD +2,0, NZDUSD +11,5, USDCHF +4,6, USDJPY −22,6, AUDUSD −12,2, USDCAD −13,9.
  - Mitlaufen −85,3 R, Gegenhandeln stark negativ. Trend- und Größenfilter helfen nur in einer Hälfte.
  - Kreuzpaare (Yahoo-15m-Daten wirken unsauber) stark negativ.
- **Gegenprobe H1-Kerze 15:00–16:00, 2,7 Jahre:** Ausbruch CRV 2 auf 10 Paaren −356 R. Nur GBPUSD (+46,1 / +9,9) und NZDUSD (+21,2 / +1,2) in beiden Zeiträumen positiv. EURUSD negativ.
- **Andere Uhrzeiten** (Ausbruch CRV 2, 7 USD-Paare): 09:00 −41,6 R, 14:30 −63,4, 15:00 −129,6, **15:30 −25,9**, 16:00 −9,8. 15:30 gehört zu den besseren, positiv ist keine.
- **Fazit:** kein belegter Vorteil. Am ehesten der Ausbruch der 15:30-Kerze mit CRV 2 auf GBPUSD. Code: `kerze_1530_taeglich.pine`.
