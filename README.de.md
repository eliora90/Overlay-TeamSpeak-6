# TeamSpeak 6 Overlay für Windows

[English](README.md) · [Русский](README.ru.md) · **Deutsch** · [Français](README.fr.md) · [Polski](README.pl.md) · [简体中文](README.zh-CN.md) · [Español](README.es.md) · [Italiano](README.it.md) · [Português (Brasil)](README.pt-BR.md) · [Türkçe](README.tr.md)

**Wer spricht gerade im TeamSpeak-Kanal?** TS6 Overlay zeigt die Teilnehmer über dem Spiel an. Ein farbiger Rahmen und ein fett gedruckter Name markieren alle, die gerade sprechen. Rote Symbole zeigen ein stummgeschaltetes Mikrofon oder eine deaktivierte Tonausgabe an.

**[Aktuelle Version für Windows x64 herunterladen](https://github.com/eliora90/Overlay-TeamSpeak-6/releases/latest)** · [MIT-Lizenz](LICENSE)

Das Overlay läuft unter Windows 10 und 11 x64 und funktioniert mit dem Beta-Client **TeamSpeak 6.0.0-beta5.3**. Diese Anleitung beschreibt v1.1.1 des unabhängigen Projekts mit zehn Oberflächensprachen.

![TeamSpeak-Overlay mit Sprecher und stummgeschaltetem Teilnehmer bei drei Transparenzstufen](assets/screenshots/teamspeak-6-overlay.png)

## TS6-Overlay einrichten

1. Starte TeamSpeak 6 auf demselben PC und tritt einem Sprachkanal bei. Nur wer das Overlay sehen möchte, muss es installieren. Du brauchst weder einen Bot noch Server-Adminrechte.
2. Aktiviere in TeamSpeak unter **Einstellungen → Remote Apps** den Zugriff und prüfe den Port. TS6 Overlay verwendet zunächst **5899**. Trage unter **Anwendung** denselben Port ein, den TeamSpeak bereits für andere Apps wie Stream Deck nutzt.
3. Lade die EXE unter **Assets** herunter, lege sie in einem festen Ordner ab und starte sie. Die Windows-Version enthält .NET. Erlaube **TS6 Overlay** den Zugriff, wenn TeamSpeak nachfragt.
4. Öffne per Rechtsklick auf das Symbol im Infobereich **Settings**. Jeder neue Build startet auf Englisch. Wähle oben **Deutsch** und klicke auf **Speichern**.

**Overlay verschieben.** Ziehe bei geöffneten Einstellungen einen Namen auf dem Bildschirm, um die ganze Liste zu verschieben. Beim Loslassen wird die Position sofort gespeichert. Beim Schließen der Einstellungen gilt wieder die bisherige Sperre.

Mit `Alt+T` oder einem Doppelklick auf das Symbol blendest du das Overlay ein und aus. Wähle **Overlay verschieben**, ziehe eine Namenszeile an die gewünschte Stelle und wähle anschließend **Overlay sperren**.

## Anzeige und Farben

- Wähle **Nur Sprechende** und deaktiviere unter **Anwendung** die Option **Statusmeldungen im Spiel anzeigen**, wenn in Gesprächspausen nichts erscheinen soll.
- Unter **Overlay** kannst du Schriftgröße, Ausrichtung, Fensterbreite und Avatarposition ändern. Im Bereich **Farben** legst du die Farben für Text, Sprecher und Hintergrund fest. **Transparenz der Kapseln** betrifft nur die Füllung. Bei 100 % bleiben Namen, Rahmen, Avatare und Symbole sichtbar.
- Änderungen siehst du sofort in der Vorschau und im Overlay. **Speichern** lässt das Fenster offen. **Abbrechen** oder Esc verwirft die Änderungen seit dem letzten Speichern.

![Deutsche Overlay-Einstellungen für Namen, Avatare und Farben](assets/screenshots/de-overlay.png)

## Namen neben dem Nickname anzeigen

Jeder Spieler kann in TeamSpeak auf seinen eigenen Nickname und dann auf den Stift klicken. Trage unter **Beschreibung** zum Beispiel `Alex` ein und speichere die Änderung. Wähle in TS6 Overlay **Nickname + Name aus Beschreibung**, um `Nickname (Alex)` zu sehen. Bei leerer Beschreibung bleibt der Nickname allein stehen.

## Verbindung und Updates

Unter **Anwendung** findest du Port, Tastenkürzel, Windows-Autostart und die Weiterleitung von Mausklicks an das Spiel. Der Verbindungsstatus steht unten im Fenster.

Mit **Nach Updates suchen** vergleichst du deine Version mit der aktuellen stabilen Veröffentlichung auf GitHub. **Beim Start nach Updates suchen** ist standardmäßig ausgeschaltet. Ist ein Update verfügbar, wähle **GitHub öffnen**, lade die neue EXE herunter, schließe die laufende Version über **Beenden** und ersetze die Datei. Die Installation erfolgt manuell.

![Port, Tastenkürzel und Update-Suche auf Deutsch](assets/screenshots/de-application.png)

## Problembehebung und lokale Daten

Prüfe bei einer leeren Liste den Port, die Freigabe und den Sprachkanal. Bei mehreren Servern verwendet TS6 Overlay die erste Verbindung. Probiere bei Problemen im Vollbild den randlosen Fenstermodus aus.

Die Verbindung zu TeamSpeak läuft lokal über `127.0.0.1`. TS6 Overlay lädt Avatare und fragt bei einer Update-Suche GitHub ab. Es sendet keine Telemetrie. Einstellungen und Schlüssel liegen in `%LocalAppData%\TS6Overlay\`. Gib `apikey-<port>.bin` niemals weiter. Windows schützt den Schlüssel für dein Benutzerkonto. Beim Umstieg auf v1.1.1 musst du TS6 Overlay möglicherweise erneut in TeamSpeak zulassen.

**Umstieg auf v1.1.1.** Deaktiviere den Autostart der vorherigen Version und beende sie über das Symbol im Infobereich. Wenn du deine Einstellungen behalten möchtest, kopiere vor dem ersten Start nur `config.json` aus dem alten Profil in den neuen Ordner.

[Aus dem Quellcode bauen (Englisch)](README.md#building-from-source)

Die erste Version entstand per Vibe Coding mit Hermes Agent (OpenAI ChatGPT 6 Sol + DeepSeek v4 flash 0713). Das Update auf v1.1.1 wurde in Codex mit ChatGPT 6.3-Astra entwickelt.

## Das Projekt unterstützen

Wenn dir das Overlay hilft und du dich bedanken möchtest, kannst du das Projekt mit einer Spende unterstützen. Prüfe vor dem Senden die Währung und das Netzwerk.

**ETH · Ethereum**

```
0xBF7aE1768f20e247A9bC0b0E86Dbc2B4c05f6EBD
```

**BTC · Bitcoin**

```
bc1q89lj338xc7m76s92mmem7am0pfa59mchcmu7ze
```

**TRX · TRON**

```
TDRiD5UBuSNdTcpq2YUsLY7ap5ePRgQNTd
```

**BNB · BNB Smart Chain (BSC)**

```
0xBF7aE1768f20e247A9bC0b0E86Dbc2B4c05f6EBD
```
