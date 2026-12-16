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
