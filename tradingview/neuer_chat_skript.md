# Skript für einen neuen Chat: OB + Golden Pocket, alles Gelernte und neue Ansätze

Stand: 16.12.2026. Dieses Dokument kopierst du komplett in einen neuen Chat. Es enthält alles, was im ersten Chat gelernt wurde, alle getesteten Regelwerte, alle Screenshot-Trades, die Testmethode und den aktuellen Code (V5, am Ende).

---

## 0. Auftrag an den neuen Chat

Du bist mein Trading-Analyst. Lies dieses Dokument vollständig, bevor du etwas tust. Dann:

1. **Reflektieren:** Fasse in 10 Sätzen zusammen, was die Strategie kann und was nicht. Nenne die drei größten Schwächen der bisherigen Arbeit.
2. **Neue Ansätze:** Schlage mindestens 5 neue Ansätze vor (Abschnitt 9 ist eine Startliste, nicht die Grenze). Jeder Ansatz braucht eine prüfbare Hypothese.
3. **Backtesten:** Teste jeden Ansatz genau wie in Abschnitt 10 beschrieben: Lern-Zeitraum und Prüf-Zeitraum getrennt, ungesehene Paare als Gegenprobe, Ergebnis in R und Prozent.
4. **Ehrlich bleiben:** Eine Regel wird nur übernommen, wenn sie im Lern- **und** im Prüf-Zeitraum **und** auf ungesehenen Paaren hilft. Sag klar, wenn etwas nicht funktioniert.
5. **Code:** Am Ende genau **einen** fertigen, vollständigen Pine-v6-Codeblock liefern.

---

## 1. Über mich und feste Regeln

- Ich spreche Deutsch. Antworten bitte auf Deutsch, kurz und klar.
- Konto: **10.000 €**, **1 % Risiko pro Trade** (1 R = 100 €). Ergebnisse immer in **Prozent bzw. R** angeben, ohne Zinseszins.
- **Immer nur einen fertigen Code** schicken, keine Code-Schnipsel.
- Chart: TradingView, Feed **FXCM**, Zeitzone im Chart UTC+1. Ich habe auch ein cTrader-Konto (cBot liegt in `ctrader/`).
- **Einstieg im 15-Minuten-Chart.**
- Alle Uhrzeiten in **deutscher Zeit (Europe/Berlin)**.
- **Arbeitszeit Mo–Fr 08:00–17:00:** In der Zeit trade ich nicht.
- **Ab 22:00 schlafe ich** und sitze nicht mehr am Rechner. Manuell kann ich also nur **ca. 17:00–22:00** (und am Wochenende, wenn der Markt zu ist) traden.
- Ich will **mindestens 20 Trades pro Monat** (gesamt über mehrere Paare).
- Mein Wunschziel war 10 % pro Monat. Der Realitätscheck dazu steht in Abschnitt 4.

---

## 2. Die Ausgangsstrategie (Video von @trades.mika, TikTok)

- **Trend:** EMA 50 über EMA 200 und Kurs über EMA 200 = nur Long (Short umgekehrt).
- **Golden Pocket:** Fibonacci 0,618–0,65 des letzten Swing-Beins (Pivot-Länge 5).
- **Orderblock (OB):** letzte Gegenkerze vor einer Impulskerze (Körper ≥ 1,5 × ATR14, Schluss über dem 5-Kerzen-Hoch bzw. unter dem 5-Kerzen-Tief). Der OB ist ungültig, wenn eine Kerze jenseits der Zone schließt.
- **Signal:** Kerze berührt OB **und** Golden Pocket, schließt in Trendrichtung (Bestätigungskerze).
- **SL:** jenseits des OB + 0,25 ATR. **TP:** 3 × Risiko (CRV 1:3). Kein Trade, wenn das Risiko > 4 ATR ist.
- Video-Regel: max. 1 Trade pro Woche (bei uns standardmäßig aus).

---

## 3. Daten und Werkzeuge (was geht, was nicht)

- **Yahoo Finance** (Host query1.finance.yahoo.com) funktioniert: H1 ca. 730 Tage (März 2024 bis 16.12.2026), **15 min nur die letzten 60 Tage** (24.09.–16.12.2026). 28 Paare geladen.
- **Kein echtes Volumen:** Yahoo-FX-Volumen ist 0. Ersatz: mittlere 15-min-Spanne je Stunde.
- **Yahoo ≠ FXCM:** Kurse weichen um 1–3 Pips ab, Yahoo hat Lücken (z. B. AUDUSD 14.10. 14:30, 15.10. 02:30) und **keine Spread-Spitzen**. Rollover-Spitzen um 23:00 deutsche Zeit (FXCM) sind im Backtest **nicht** sichtbar.
- **Dukascopy** liefert Fehler 429 (gesperrt). TikTok ist blockiert.
- Pine-Code kann der Chat nicht selbst in TradingView ausführen. Der Python-Nachbau ist die Testbasis, TradingView ist die Kontrolle durch mich.
- Kosten im Test: 1 Pip pro Trade (JPY-Paare 0,01). Treffen SL und TP in derselben Kerze, zählt der SL.
- Einstieg im Python-Test: Open der Kerze nach dem Signal (Pine: Schlusskurs der Signalkerze, gefüllt beim nächsten Open).

---

## 4. Was gelernt wurde (mit Zahlen)

### 4.1 Grundsätzlich
- **Die Rohstrategie verliert.** H1, 20 Paare, ca. 2,7 Jahre: **−97,4 R**. Die Trefferquote liegt bei ca. 24–28 %, Break-even bei CRV 1:3 liegt bei 25 %. Der Vorteil ist also höchstens klein.
- **Kein belegter Vorteil.** Alle Verbesserungen hängen stark vom Zeitraum ab: 2025 war schlecht, 2026 gut.
- **Überanpassung ist die größte Gefahr.** Von 5 Anpassungen in den Iterationen wurden 3 im Prüf-Zeitraum verworfen. V3 war auf 20 Paaren +36,7 R, auf **10 ungesehenen Paaren −17,3 R**.

### 4.2 Was half (am robustesten)
| Regel | Wirkung | Status |
|---|---|---|
| **Großtrend-Filter** (H1-EMA 4800 ≈ Tages-EMA 200) | H1 20 Paare: −97,4 R → −38,6 R | übernommen |
| **Abstand Impuls → Signal ≥ 1–3 Kerzen** (kein Signal auf der Impulskerze selbst) | H1 28 Paare (V3): +19,9 R → +33,2 R, DD 36 → 23; 15m: DD 23 → 15–16 | **V5 übernommen (3)** |
| **Uhrzeit 17–21 Uhr sperren** | H1 alle Signale: 17–21 Uhr = **−51,6 R** (schlechtestes Fenster); 15m ebenfalls negativ (−6,8 R) | bestätigt |
| V3-Paket: Sperre 12–20 UTC + Mindeststopp 1,24 ATR | H1 28 Paare: +33,2 R, DD 23, Lern +6,7 / 2026 +26,5 | bester H1-Stand |
| Break-even ab 1 R | V3 20 Paare: +36,7 → +46,8 R, DD 26 → 14,6 | optional |

### 4.3 Was nicht half oder nicht robust war
- **Lockerere Regeln für mehr Trades** (Impuls 1,2, kürzerer Großtrend): ≥ 20 Trades/Monat erreichbar, aber auf neuen Paaren −12 R und DD 45–77 R.
- **Körper-Filter** der Signalkerze (≤ 0,6 der Spanne): im 15m-Test auf 6 Paaren stark, auf H1 umgekehrt. Zeitrahmenabhängig, deshalb standardmäßig aus.
- **Maximales OB-Alter:** H1 schlechter (12 Kerzen: −5,2 R statt +33,2), 15m mit 32 Kerzen besser (+39,4 statt +25,6). Widersprüchlich, deshalb aus.
- **Pause nach SL** (gleiche Richtung): H1 −42,3 → −12,5 R, 15m +25,6 → +23,0 R. Gemischt, deshalb aus (Input vorhanden).
- **SL direkt an EMA 50/200, winziger Stopp, Riesen-Impuls, Kurs direkt an EMA 50:** Im Screenshot auffällig, in den Daten nicht stabil (siehe Abschnitt 7).
- **10 % pro Monat:** V3 schafft im Schnitt ca. 1,1 %/Monat bei 1 % Risiko (Median +0,3 %, 2 von 33 Monaten ≥ 10 %). 10 %/Monat bräuchten 6–11 % Risiko pro Trade bei historischem Drawdown von 100–290 %. **Nicht seriös erreichbar.**

### 4.4 Uhrzeit (deutsche Zeit)
- Aktivität (15-min-Spanne als Volumen-Ersatz): Spitze **14–17 Uhr** (Faktor 1,30–1,35), 09 Uhr 1,20, Tief 19–22 Uhr. 23 Uhr = Rollover-Effekt.
- Meistgehandelter Markt: **EUR/USD** (BIS-Umfrage 2022). London öffnet 09:00, New York 14:00 deutscher Zeit.
- H1-Ergebnis nach Einstiegsstunde: 00–10 Uhr positiv, 10–24 Uhr negativ, schlechteste Stunden 15 und 17 Uhr.
- **Deine freien Zeiten:**
  - Nur 17–22 Uhr (manuell): H1 **−42,1 R**, 15m −2,3 R. **Schlechtestes Fenster.**
  - 17–22 + 06–08 Uhr: H1 −33,9 R.
  - Nur nachts 22–08 Uhr: H1 **+12,1 R** (Lern −2,1 / 2026 +14,2), 15m +8,9 R. Braucht aber einen Automaten oder Alarm, weil du schläfst.
  - 22–10 Uhr: H1 +23,8 R, 15m +20,1 R (08–10 Uhr fällt aber in deine Arbeitszeit).
  - Im Lern-Zeitraum 2024–2025 ist **jedes** Nachtfenster nur ±0. Der Gewinn kommt aus 2026.

### 4.5 Trade-Anzahl
- 15m: ca. 2,2 Trades pro Paar und Monat → für 20 Trades/Monat braucht es 9–10 Paare. Mit dem Nachtfenster ca. 36 Trades pro Monat auf 28 Paaren.
- H1 V3: ca. 10 Trades pro Monat auf 28 Paaren.

### 4.6 Durchschnittskerze im Anstieg (15m, 28 Paare, 60 Tage, 2.832 Impulse)
- Impulskerze: Körper im Mittel **16,3 Pips** (Median 13,4), Spanne 21,7 Pips = **2,2 × ATR**. Normale Kerze (ATR14): 7,4 Pips.
- Der ganze Anstieg bis zur Impulskerze: ca. **6 Kerzen**, Durchschnittskerze 11,4 Pips Spanne / 6,9 Pips Körper, gesamt **32,8 Pips**.
- Pro Paar (Körper Impulskerze / ATR / Anstieg gesamt): EURUSD 9,9 / 4,5 / 21,6 · GBPUSD 11,1 / 5,2 / 24,1 · USDJPY 20,0 / 9,2 / 40,7 · AUDUSD 7,3 / 3,3 / 15,3 · NZDUSD 6,4 / 3,0 / 13,3 · USDCHF 12,5 / 5,7 / 25,8 · EURGBP 5,9 / 2,8 / 12,2 · EURJPY 22,5 / 10,4 / 48,8 · GBPJPY 26,1 / 12,4 / 53,6.
- Stopp der Trades: im Mittel 14,8 Pips = 1,64 ATR (TP-Trades 12,7 Pips, SL-Trades 15,9 Pips).

### 4.7 Bester Markt
- V3 H1: USDJPY +21,5 R (22 Trades), EURJPY +11,6, NZDUSD +10,5, NZDJPY +8,6. Mit Break-even: USDJPY +23,5, NZDUSD +13,1. Klein und nicht garantiert stabil.

---

## 5. Alle getesteten Regelwerte

| Parameter | Getestete Werte | Ergebnis / Wahl |
|---|---|---|
| CRV | 1,5, 2, 2,5, **3**, 4 | 3 behalten (1:2 auf V3 nicht besser) |
| Impuls-Körper (× ATR) | 1,0, 1,2, **1,5**, 1,8, 2,2 | 1,5; 1,0–1,2 mehr Trades, aber nicht robust |
| Pivot-Länge | 3, **5** | 5 |
| Golden Pocket | **0,618–0,65**, 0,55–0,7, 0,5–0,786 | Original; breitere Zone = mehr Trades, mehr Drawdown |
| SL-Puffer | 0,1, **0,25**, 0,5, 0,75 ATR | 0,25 |
| Max. Risiko | 2, 3, **4** ATR | 4 |
| Min. Stopp | 0, 1,2, **1,24** (H1), 1,3, 1,5 ATR | H1 1,24; 15m aus |
| Großtrend-EMA (H1) | aus, 600, 1200, 2400, **4800**, 7200, 9600 (mit/ohne Steigung) | 4800 (≈ Tages-EMA 200) |
| Körper Signalkerze | 0,3 … 1,0 | 15m 0,6 gut auf 6 Paaren, H1 nicht → aus |
| Sperrstunden | 12–20 UTC, 08–17, 17–21, 17–22, 22–08, 00–08, 00–10, 22–10 Berlin | siehe 4.4 |
| Break-even | aus, **1,0**, 1,5, 2,0 R | 1,0 optional |
| Zeit-Stopp | aus, 24, 48, 96 Kerzen | aus |
| 1 Trade/Woche | an/aus | aus |
| **Abstand Impuls → Signal** | 0, 1, 2, **3** | **3** (Fehlerkorrektur) |
| Max. OB-Alter | aus, 12, 16, 24, 32, 48, 64, 96, 128 | widersprüchlich → aus |
| Pause nach SL | aus, 8 (H1), 32 (15m) Kerzen | gemischt → aus |
| Kerzen-/Linienmerkmale | Abstand zu EMA 50/200/Tages-EMA, SL-Lage zur EMA, Impulsgröße, OB-Alter, Lauf 10/60 Kerzen, ATR-Verhältnis, Docht, Schlusslage, EMA-Steigung, Sweep | keines stabil über H1-Lern, H1-2026 und 15m |

---

## 6. Alle Screenshot-Trades (15 min), mit Linien und Pip-Abständen

| # | Paar, Zeit (deutsch) | Richtung | Einstieg | SL (Pips) | TP (Pips) | Ergebnis | Linien / Muster davor |
|---|---|---|---|---|---|---|---|
| 1 | EURGBP | Short | 0.84792 | 0.84877 (8,5) | 0.84536 (25,6) | SL | Signalkerze mit langem oberem Docht über dem OB, danach ca. 100 Kerzen seitwärts, SL gerissen, TP erst später |
| 2 | EURGBP | Long | 0.83697 | 0.83656 (4) | 0.83820 | SL | EMAs flach und verschlungen, Kurs fiel sofort durch den SL |
| 3 | EURGBP | Short | 0.83442 | 0.83501 (6) | 0.83265 (18) | TP | Kurs lief zuerst zum TP |
| 4 | EURGBP | Long | 0.83527 | 0.83472 (5,5) | 0.83693 | TP | Sehr langer Docht unter den SL (Stop-Run), dann steiler Anstieg |
| 5 | USDCAD | Long | 1.43926 | 1.43793 (13) | ca. 1.44326 | TP | Spike unter das SL-Niveau, dann bullische Engulfing-Kerze |
| 6 | AUDUSD Do 19.11. ca. 01:30 | Short | 0.66962 | 0.67221 (25,9) | 0.66184 (77,8) | TP nach ca. 44 h | Signal **auf der Impulskerze selbst** (Einstieg am Ende der Bewegung), Kurs kam bis **1,2 Pips** an den SL |
| 7 | AUDUSD Di 24.11. ca. 02:45 | Short | ca. 0.66285 | ca. 0.66459 (17,4) | 0.6570 (58,5) | SL 24.11. 13:30, danach TP-Niveau 25.11. 08:15 | OB 46 Kerzen (11 h) alt, Seitwärtsphase um EMA 50/200, EMA 50 3 Pips über Einstieg, **SL 2 Pips unter EMA 200** → Stop-Run |
| 8 | AUDUSD Di 13.10. ca. 20:00 | Long | 0.69849 | 0.69777 (7,2) | 0.70066 (21,7) | SL ca. 3 h später (laut Kerzenzählung um 23 Uhr = Rollover), TP-Niveau am 14.10. ca. 09:15 | Signal **auf der Impulskerze** (+6,3 Pips Körper, 2,6 ATR), ATR nur 2,4 Pips, **SL genau auf EMA 50**, Einstieg 4 Pips über Tages-EMA, Asien-Ruhephase |
| 9 | AUDUSD Do 15.10. ca. 02:15 | Short | 0.69588 | 0.69771 (18,3) | 0.69039 (54,9) | TP nach ca. 12,5 h, max. 3,5 Pips gegen uns | Signal **auf einer Riesen-Impulskerze** (ca. 20 Pips, 7–8 ATR), SL 1 Pip über EMA 50, 3 Pips unter EMA 200 |
| 10–12 | AUDUSD 15.10. ca. 20:30, 23:00, 16.10. ca. 01:15 | 3 × Short | ca. 0.6919 / 0.6918 | 0.69235 (4,5–5,7) | 0.69059 / 0.69006 / 0.68976 (13–20) | alle SL | Kurs war schon 110 Pips gefallen (0,7015 → 0,6899), dann **Sweep-Kerze** nach oben (15.10. 14:30, Tief 0,69046, +7,2 Pips), Seitwärtsband 0,6919–0,6925 mit 0,5–1,5-Pip-Kerzen, **SL direkt unter EMA 50**, EMA 200 34 Pips höher, Tages-EMA 60 Pips höher. Drei Einstiege hintereinander in dieselbe Zone |

### Auffällige Wiederholungen in den Screenshots
- **Stop-Run, dann TP:** Trades 1, 7, 8 wurden ausgestoppt und der Kurs lief danach zum TP. Trades 4 und 5 überlebten einen Stop-Run nur knapp.
- **SL direkt an einer EMA (≤ 2 Pips):** 5 von 6 AUDUSD-Verlierern. Gewinner 9 hatte das aber auch.
- **Signal auf der Impulskerze:** Trades 6, 8, 9 (2 Gewinner, 1 Verlierer). Im Datentest im Schnitt schlechter, deshalb V5 mit Abstand 3.
- **Mehrfach-Einstieg in dieselbe Zone nach SL:** Trades 10–12.
- **Kleine Stopps in Ruhephasen (ATR 2–3 Pips, Nacht/Rollover):** Trades 2, 8, 10–12.

---

## 7. Was die Daten zu diesen Mustern sagen

Geprüft auf H1-Lern (2024–2025), H1-2026 und 15m (60 Tage), je 28 Paare:

| Muster | H1-Lern | H1-2026 | 15m | Urteil |
|---|---|---|---|---|
| SL ≤ 0,3 ATR an EMA 50 | −0,50 R/Trade (vs −0,13) | gleich | besser | nicht stabil |
| SL ≤ 0,3 ATR an EMA 200 | besser | −0,68 (vs +0,26) | besser | nicht stabil |
| Stopp < 6 Pips | kaum Fälle | kaum Fälle | **besser** (+0,87) | Yahoo hat keine Spread-Spitzen, deshalb hier nicht prüfbar |
| Signal ≤ 5 Kerzen nach Impuls | ±0 | −0,53 | −0,25 | eher schlecht → Abstand-Regel |
| Riesen-Impuls ≥ 3 ATR | −0,29 | +0,52 | −0,13 | nicht stabil |
| Einstieg 17–21 Uhr | stark negativ | negativ | negativ | **stabil schlecht** |

**Folgerung:** Nur zwei Regeln sind über alle Prüfungen stabil: der Großtrend-Filter und das Meiden von 17–21 Uhr. Die Abstand-Regel ist gut belegt. Der Rest ist Rauschen bei der aktuellen Datenmenge.

---

## 8. Fehler und Fallen aus dem ersten Chat (nicht wiederholen)

1. **Signal auf der Impulskerze** (V1–V4): Der OB wird in derselben Kerze gesetzt und berührt. Gefixt in V5 (Abstand ≥ 3 Kerzen).
2. **JPY-Kosten** waren zuerst zu niedrig (Pip 0,0001 statt 0,01). Gefixt.
3. **Prüf-Zeitraum als Entscheidungshilfe benutzt** (Mindeststopp): Das ist Datenleck. Der Prüf-Zeitraum darf nur einmal am Ende befragt werden.
4. **Nur Gewinner-Paare angeschaut:** V3 brach auf neuen Paaren ein (−17,3 R). Immer ungesehene Paare testen.
5. **Ergebnis-Anzeige in V4** hing vom Strategy-Tester ab und fehlte in den Screenshots. V5 berechnet sie selbst aus den Kerzen.
6. **Positionsgröße** war in V4 fest (20.000 Einheiten) statt 1 % Risiko. V5 rechnet 1 % vom Startkapital.
7. **Zeitschätzungen:** Tests dauern Sekunden bis Minuten, nicht 10–20 Minuten.
8. **Feed-Unterschiede:** Yahoo ≠ FXCM. Einzelne Trades können verschieden ausgehen (Trade 8: Yahoo TP, FXCM SL).

---

## 9. Neue Ansätze, die der neue Chat testen soll (Startliste)

1. **Limit-Order am OB statt Markt-Einstieg** (passt zu deinem Alltag): Abends 17–22 Uhr die Zone markieren und eine Limit-Order mit SL/TP setzen, die nachts automatisch füllt. Test: Einstieg am OB-Rand oder in der Mitte des Golden Pocket, Verfall nach X Stunden.
2. **SL hinter die Struktur statt hinter den OB:** hinter das letzte Swing-Hoch/-Tief bzw. hinter EMA 50/200 + Puffer, damit Stop-Runs nicht treffen. Dafür das CRV auf 2–2,5 senken.
3. **Teilgewinn:** 50 % bei 1,5 R, Rest mit Break-even bis 3–4 R.
4. **Tagesrichtung:** Vortageshoch/-tief und Asien-Range als Filter (nur Long über dem Vortageshoch usw.).
5. **Volatilitätsregime:** nur traden, wenn die ATR(14) im 15m größer als X Pips ist (Ruhephasen und Rollover meiden), oder Mindeststopp in Pips je Paar.
6. **London-Open-Ansatz 09–11 Uhr** als Vergleich, auch wenn du dann arbeitest (nur mit Automat).
7. **Portfolio statt Einzelpaar:** 10 Paare gleichzeitig, max. 2 offene Trades, Korrelation (z. B. EURUSD/GBPUSD) begrenzen.
8. **Walk-forward:** Parameter auf 6 Monaten wählen, auf den nächsten 3 Monaten testen, rollierend.
9. **Monte-Carlo:** Trade-Reihenfolge 10.000-mal mischen, Drawdown-Verteilung für 1 % Risiko angeben.
10. **Bessere Daten:** TradingView-Export der „Liste der Trades“ (FXCM) oder cTrader-Backtest für 15m über mehr als 60 Tage.
11. **Automatisierung für die Nacht:** cTrader-cBot (`ctrader/ObTrendGoldenPocket.cs`) auf V5-Regeln bringen, damit Trades 22–08 Uhr ohne dich laufen.

---

## 10. Testprotokoll (genau so backtesten)

1. **Daten:** Yahoo H1 (730 Tage) für 28 Paare, Yahoo 15m (60 Tage). Major-Liste: EURUSD, GBPUSD, USDJPY, AUDUSD, USDCAD, NZDUSD, USDCHF, EURGBP, EURJPY, GBPJPY. Weitere: AUDJPY, CADJPY, CHFJPY, EURAUD, EURCAD, EURCHF, EURNZD, GBPAUD, GBPCHF, NZDJPY, AUDCAD, AUDCHF, AUDNZD, CADCHF, GBPCAD, GBPNZD, NZDCAD, NZDCHF.
2. **Motor:** Python, Kerze für Kerze, Einstieg beim Open nach dem Signal, SL zuerst bei Doppeltreffer, 1 Pip Kosten, 1 R = 1 % von 10.000 €.
3. **Aufteilung:** Lernen < 01.01.2026, Prüfen = 2026. Zusätzlich 8–10 Paare komplett ungesehen lassen.
4. **Jede Regel einzeln** gegen die Basis testen, dann kombinieren. Merkmale je Trade mitloggen (Uhrzeit Berlin, Wochentag, Stopp in Pips und ATR, Abstände zu EMAs, Impulsgröße, OB-Alter, Kerzenkörper/Docht).
5. **Annahme nur, wenn** Lern **und** Prüf **und** ungesehene Paare besser sind und der Drawdown nicht steigt.
6. **Ausgabe:** Trades, Trefferquote, Summe R (= % bei 1 %), max. Drawdown in R, Trades pro Monat, Ergebnis pro Paar (letzte 30 Trades), Monatsstatistik (Mittel, Median, schlechtester Monat).
7. **Screenshot-Trades** von mir immer Kerze für Kerze gegen die Daten prüfen (Zeit, Einstieg, SL, TP, Linien in Pips, Muster davor) und die Erkenntnis als Hypothese wieder in Schritt 4 testen.

---

## 11. Aktueller Code: V5 (Pine v6)

Datei: `tradingview/ob_gp_15m_v5.pine`. Standard: Großtrend Tages-EMA 200, Abstand Impuls → Signal 3 Kerzen, Handelsfenster 22–08 Uhr deutsche Zeit, 1 % Risiko, CRV 1:3. Optional: OB-Alter, Pause nach SL, Break-even, zweites Zeitfenster.

```pine
//@version=6
// OB + Trend + Golden Pocket, V5 (15-Minuten-Chart, deutsche Zeit)
// Aenderungen gegenueber V4:
//  1) Fehlerkorrektur: Das Signal darf nicht auf der Impulskerze selbst kommen. Zwischen Impuls und Einstieg muessen mind. "Abstand" Kerzen liegen.
//  2) Handelsfenster statt Arbeitszeit-Sperre: Standard 22:00-08:00 deutsche Zeit (Test: Abend 17-22 Uhr war das schlechteste Fenster).
//     Da du nachts schlaefst, muss dafuer ein Alarm/Automat laufen (TradingView-Alarm -> Broker/cBot), manuell ist das nicht machbar.
//  3) Optional: maximales Alter des Orderblocks, Pause nach Stop-Loss, Risiko 1 % vom Startkapital pro Trade (Positionsgroesse automatisch).
//  4) Ergebnis-Beschriftung (Take-Profit / Stop-Loss / Break-even) wird jetzt selbst aus den Kerzen berechnet,
//     nicht mehr aus dem Strategy-Tester. Sie erscheint damit immer. Bei Unterschieden zaehlt der Strategy-Tester.
// Test (Python, 28 Paare): siehe tradingview/trade_journal.md. Keine belegte Gewinn-Strategie.
strategy("OB + Golden Pocket V5 (15m, Nachtfenster, deutsche Zeit)", overlay = true,
     initial_capital = 10000, currency = currency.USD,
     default_qty_type = strategy.fixed, default_qty_value = 10000,
     margin_long = 1, margin_short = 1,
     pyramiding = 0, commission_type = strategy.commission.cash_per_order,
     commission_value = 0.5, slippage = 5, max_boxes_count = 500, max_labels_count = 500)

// ---- Inputs ----
rr          = input.float(3.0,  "CRV (Reward : Risk)", minval = 0.5, step = 0.5)
riskPct     = input.float(1.0,  "Risiko pro Trade (% vom Startkapital)", minval = 0.1, step = 0.1)
emaFastLen  = input.int(50,     "Trend: EMA schnell", minval = 2)
emaSlowLen  = input.int(200,    "Trend: EMA langsam", minval = 2)
pivLen      = input.int(5,      "Swing-Pivot Laenge", minval = 2)
gpTopPct    = input.float(0.618, "Golden Pocket von", step = 0.001)
gpBotPct    = input.float(0.65,  "Golden Pocket bis", step = 0.001)
impMult     = input.float(1.5,  "Impuls-Kerze: Koerper >= x ATR", step = 0.1)
obLookback  = input.int(10,     "Orderblock: Rueckblick (Kerzen)", minval = 2)
minGap      = input.int(3,      "Mindestabstand Impuls -> Einstieg (Kerzen, 0 = wie V4)", minval = 0)
obMaxAge    = input.int(0,      "Orderblock hoechstens x Kerzen alt (0 = aus, Test 15m: 32-64)", minval = 0)
atrLen      = input.int(14,     "ATR Laenge", minval = 1)
slBufATR    = input.float(0.25, "SL-Puffer (x ATR)", step = 0.05)
maxRiskATR  = input.float(4.0,  "Max. Risiko (x ATR), sonst kein Trade", step = 0.5)
minRiskATR  = input.float(0.0,  "Min. Stopp-Abstand (x ATR), 0 = aus (H1-Test: 1.25)", minval = 0.0, step = 0.05)
maxBodyPct  = input.float(1.0,  "Signalkerze: Koerper max. x der Kerzenspanne (1.0 = aus)", minval = 0.1, maxval = 1.0, step = 0.05)
htfLen      = input.int(200,    "Grosstrend: EMA-Laenge auf dem Tageschart (0 = aus)", minval = 0)
winOn       = input.bool(true,  "Handelsfenster benutzen (ausserhalb keine neuen Trades)")
winFrom     = input.int(22,     "Fenster 1 ab Stunde (deutsche Zeit)", minval = 0, maxval = 23)
winTo       = input.int(8,      "Fenster 1 bis vor Stunde (kleiner als 'ab' = ueber Mitternacht)", minval = 0, maxval = 24)
win2From    = input.int(0,      "Fenster 2 ab Stunde (gleich wie bis = aus)", minval = 0, maxval = 23)
win2To      = input.int(0,      "Fenster 2 bis vor Stunde", minval = 0, maxval = 24)
coolBars    = input.int(0,      "Pause nach Stop-Loss in gleicher Richtung (Kerzen, 0 = aus, Test: 32)", minval = 0)
beR         = input.float(0.0,  "Break-even: SL auf Einstieg ab x R Gewinn (0 = aus, Test-Empfehlung 1.0)", minval = 0.0, step = 0.25)
oneWeekly   = input.bool(false, "Max. 1 Trade pro Woche (Video: an; Journal-Test: aus)")
lineW       = input.int(1,      "Linienbreite SL/TP/Einstieg", minval = 1, maxval = 4)
showBoxes   = input.bool(true,  "Risiko-/Ziel-Boxen anzeigen")
boxW        = input.int(150,    "Breite der Trade-Box (Kerzen)", minval = 5, maxval = 400)

// ---- Basis ----
atr    = ta.atr(atrLen)
emaF   = ta.ema(close, emaFastLen)
emaS   = ta.ema(close, emaSlowLen)
trendUp = emaF > emaS and close > emaS
trendDn = emaF < emaS and close < emaS
// Grosstrend: nur Long ueber, nur Short unter der Tages-EMA (Vortageswert, damit nichts nachtraeglich springt)
emaH     = request.security(syminfo.tickerid, "D", ta.ema(close, math.max(htfLen, 1))[1], lookahead = barmerge.lookahead_on)
htfLongOk  = htfLen == 0 or close > emaH
htfShortOk = htfLen == 0 or close < emaH

// ---- Swings (fuer Fibonacci-Bein) ----
var float lastPH = na
var float lastPL = na
var int   phBar  = na
var int   plBar  = na
ph = ta.pivothigh(high, pivLen, pivLen)
pl = ta.pivotlow(low, pivLen, pivLen)
if not na(ph)
    lastPH := ph
    phBar  := bar_index - pivLen
if not na(pl)
    lastPL := pl
    plBar  := bar_index - pivLen

legUp = not na(phBar) and not na(plBar) and phBar > plBar and lastPH > lastPL
legDn = not na(phBar) and not na(plBar) and plBar > phBar and lastPH > lastPL
rng   = lastPH - lastPL
gpLongTop  = lastPH - gpTopPct * rng
gpLongBot  = lastPH - gpBotPct * rng
gpShortBot = lastPL + gpTopPct * rng
gpShortTop = lastPL + gpBotPct * rng

// ---- Orderblocks (mit Merken der Impuls-Kerze fuer Mindestabstand und Alter) ----
var float obBullHi = na
var float obBullLo = na
var float obBearHi = na
var float obBearLo = na
var int   obBullBar = na
var int   obBearBar = na
body = math.abs(close - open)
bullImpulse = close > open and body >= impMult * atr and close > ta.highest(high, 5)[1]
bearImpulse = close < open and body >= impMult * atr and close < ta.lowest(low, 5)[1]
if bullImpulse
    for i = 1 to obLookback
        if close[i] < open[i]
            obBullHi := high[i]
            obBullLo := low[i]
            obBullBar := bar_index
            break
if bearImpulse
    for i = 1 to obLookback
        if close[i] > open[i]
            obBearHi := high[i]
            obBearLo := low[i]
            obBearBar := bar_index
            break
if not na(obBullLo) and close < obBullLo
    obBullHi := na
    obBullLo := na
    obBullBar := na
if not na(obBearHi) and close > obBearHi
    obBearHi := na
    obBearLo := na
    obBearBar := na
bullAgeOk = not na(obBullBar) and bar_index - obBullBar >= minGap and (obMaxAge == 0 or bar_index - obBullBar <= obMaxAge)
bearAgeOk = not na(obBearBar) and bar_index - obBearBar >= minGap and (obMaxAge == 0 or bar_index - obBearBar <= obMaxAge)

// ---- Signale: Kerze beruehrt Orderblock UND Golden Pocket, im Trend, mit Bestaetigungskerze ----
longTouch  = not na(obBullHi) and bullAgeOk and low <= obBullHi and high >= obBullLo and low <= gpLongTop and high >= gpLongBot
shortTouch = not na(obBearHi) and bearAgeOk and high >= obBearLo and low <= obBearHi and high >= gpShortBot and low <= gpShortTop

weekKey = year * 100 + weekofyear
var int lastTradeWeek = na
weekOk = not oneWeekly or na(lastTradeWeek) or lastTradeWeek != weekKey
var int lastLossL = na
var int lastLossS = na
coolOkL = coolBars == 0 or na(lastLossL) or bar_index - lastLossL >= coolBars
coolOkS = coolBars == 0 or na(lastLossS) or bar_index - lastLossS >= coolBars

longSl  = obBullLo - slBufATR * atr
shortSl = obBearHi + slBufATR * atr
longRisk  = close - longSl
shortRisk = shortSl - close

bodyOk   = math.abs(close - open) <= maxBodyPct * (high - low)
// Einstieg erfolgt zum Ende der Signalkerze: deren Schlusszeit in deutscher Zeit entscheidet
hrDE     = hour(time_close, "Europe/Berlin")
inWin1   = winFrom != winTo and (winFrom < winTo ? (hrDE >= winFrom and hrDE < winTo) : (hrDE >= winFrom or hrDE < winTo))
inWin2   = win2From != win2To and (win2From < win2To ? (hrDE >= win2From and hrDE < win2To) : (hrDE >= win2From or hrDE < win2To))
timeOk   = not winOn or inWin1 or inWin2
longSig  = trendUp and legUp and longTouch and bodyOk and htfLongOk and timeOk and coolOkL and close > open and longRisk >= minRiskATR * atr and longRisk <= maxRiskATR * atr
shortSig = trendDn and legDn and shortTouch and bodyOk and htfShortOk and timeOk and coolOkS and close < open and shortRisk >= minRiskATR * atr and shortRisk <= maxRiskATR * atr

// ---- Einstieg ----
// Positionsgroesse: riskPct % vom Startkapital geteilt durch den Stopp-Abstand (exakt bei USD als Kurswaehrung, sonst naeherungsweise)
var float pendEn = na
var float pendSl = na
var float pendTp = na
var float beTp = na
int newDir = 0
flat = strategy.position_size == 0
if flat and weekOk and longSig
    qtyL = math.max(1, math.floor(strategy.initial_capital * riskPct / 100 / longRisk))
    strategy.entry("Long", strategy.long, qty = qtyL)
    strategy.exit("Long Exit", "Long", stop = longSl, limit = close + rr * longRisk)
    pendEn := close
    pendSl := longSl
    pendTp := close + rr * longRisk
    beTp := pendTp
    newDir := 1
    lastTradeWeek := weekKey
if flat and weekOk and shortSig
    qtyS = math.max(1, math.floor(strategy.initial_capital * riskPct / 100 / shortRisk))
    strategy.entry("Short", strategy.short, qty = qtyS)
    strategy.exit("Short Exit", "Short", stop = shortSl, limit = close - rr * shortRisk)
    pendEn := close
    pendSl := shortSl
    pendTp := close - rr * shortRisk
    beTp := pendTp
    newDir := -1
    lastTradeWeek := weekKey

// ---- Break-even fuer den Strategy-Tester ----
if beR > 0 and not na(pendSl)
    if strategy.position_size > 0 and high >= strategy.position_avg_price + beR * math.abs(strategy.position_avg_price - pendSl)
        strategy.exit("Long Exit", "Long", stop = strategy.position_avg_price, limit = beTp)
    if strategy.position_size < 0 and low <= strategy.position_avg_price - beR * math.abs(strategy.position_avg_price - pendSl)
        strategy.exit("Short Exit", "Short", stop = strategy.position_avg_price, limit = beTp)

// ---- Trade einzeichnen + Ergebnis selbst berechnen ----
// Eigene Mitfuehr-Logik: ab der Kerze nach dem Signal wird je Kerze geprueft, ob SL oder TP erreicht wurde.
// Treffen beide in derselben Kerze zu, zaehlt der SL (wie im Backtest, vorsichtig).
var line enLine = na
var line slLine = na
var line tpLine = na
var box riskBox = na
var box rewardBox = na
var bool tradeActive = false
var int   trDir  = 0
var int   trBar  = na
var float trEn   = na
var float trSl   = na
var float trTp   = na
var float trRisk = na
var bool  trBE   = false

if tradeActive and bar_index > trBar
    hitSl = trDir == 1 ? low <= trSl : high >= trSl
    hitTp = trDir == 1 ? high >= trTp : low <= trTp
    if hitSl or hitTp
        isBE = hitSl and trBE
        win  = hitTp and not hitSl
        resR = hitSl ? (trBE ? 0.0 : -1.0) : rr
        box.set_bgcolor(rewardBox, color.new(color.aqua, win ? 55 : 92))
        box.set_bgcolor(riskBox, color.new(color.red, win or isBE ? 92 : 55))
        line.set_width(win ? tpLine : slLine, lineW + 1)
        label.new(bar_index, hitSl ? trSl : trTp, (isBE ? "BREAK-EVEN " : win ? "TAKE-PROFIT +" : "STOP-LOSS ") + str.tostring(resR, "#.0") + " R  (" + str.tostring(resR * riskPct / 100 * strategy.initial_capital, "#") + " USD)",
             style = win ? label.style_label_down : label.style_label_up, color = isBE ? color.gray : win ? color.green : color.red, textcolor = color.white, size = size.small)
        if hitSl and not trBE
            if trDir == 1
                lastLossL := bar_index
            else
                lastLossS := bar_index
        tradeActive := false
    else if beR > 0 and not trBE and (trDir == 1 ? high >= trEn + beR * trRisk : low <= trEn - beR * trRisk)
        trBE := true
        trSl := trEn

if newDir != 0
    isL = newDir == 1
    xr = bar_index + boxW
    riskBox   := box.new(bar_index, isL ? pendEn : pendSl, xr, isL ? pendSl : pendEn, border_color = na, bgcolor = color.new(color.red, showBoxes ? 82 : 100))
    rewardBox := box.new(bar_index, isL ? pendTp : pendEn, xr, isL ? pendEn : pendTp, border_color = na, bgcolor = color.new(color.aqua, showBoxes ? 75 : 100))
    enLine := line.new(bar_index, pendEn, xr, pendEn, color = color.gray, style = line.style_dashed, width = lineW)
    slLine := line.new(bar_index, pendSl, xr, pendSl, color = color.red, width = lineW)
    tpLine := line.new(bar_index, pendTp, xr, pendTp, color = color.green, width = lineW)
    label.new(xr, pendEn, "Einstieg " + str.tostring(pendEn, format.mintick), style = label.style_label_left, color = color.gray, textcolor = color.white, size = size.small)
    label.new(xr, pendSl, "SL " + str.tostring(pendSl, format.mintick), style = label.style_label_left, color = color.red, textcolor = color.white, size = size.small)
    label.new(xr, pendTp, "TP " + str.tostring(pendTp, format.mintick), style = label.style_label_left, color = color.green, textcolor = color.white, size = size.small)
    tradeActive := true
    trDir  := newDir
    trBar  := bar_index
    trEn   := pendEn
    trSl   := pendSl
    trTp   := pendTp
    trRisk := math.abs(pendEn - pendSl)
    trBE   := false

// ---- Darstellung ----
plot(emaF, "EMA schnell", color = color.new(color.orange, 0))
plot(emaS, "EMA langsam", color = color.new(color.blue, 0))
plot(htfLen > 0 ? emaH : na, "Grosstrend (Tages-EMA)", color = color.new(color.purple, 0), linewidth = 2)
plot(obBullLo, "Bull-OB unten", color = color.new(color.green, 60), style = plot.style_linebr)
plot(obBullHi, "Bull-OB oben", color = color.new(color.green, 60), style = plot.style_linebr)
plot(obBearLo, "Bear-OB unten", color = color.new(color.red, 60), style = plot.style_linebr)
plot(obBearHi, "Bear-OB oben", color = color.new(color.red, 60), style = plot.style_linebr)
plotshape(flat and weekOk and longSig, "Long", shape.triangleup, location.belowbar, color.green, size = size.small)
plotshape(flat and weekOk and shortSig, "Short", shape.triangledown, location.abovebar, color.red, size = size.small)
bgcolor(winOn and not timeOk ? color.new(color.gray, 94) : na, title = "Ausserhalb Handelsfenster")
```
