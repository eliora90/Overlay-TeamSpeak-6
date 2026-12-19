# Overlay di TeamSpeak 6 per Windows

[English](README.md) · [Русский](README.ru.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Polski](README.pl.md) · [简体中文](README.zh-CN.md) · [Español](README.es.md) · **Italiano** · [Português (Brasil)](README.pt-BR.md) · [Türkçe](README.tr.md)

**Scopri chi sta parlando su TeamSpeak 6 senza uscire dal gioco.** TS6 Overlay mostra i partecipanti al canale vocale. Il nome di chi parla appare in grassetto con un bordo colorato, anche quando parlano più persone insieme. Due icone rosse distinte segnalano il microfono disattivato e l’audio disattivato.

**[Scarica l’ultima versione per Windows x64](https://github.com/eliora90/Overlay-TeamSpeak-6/releases/latest)** · [Licenza MIT](LICENSE)

L’overlay funziona su Windows 10 e 11 a 64 bit con il client beta **TeamSpeak 6.0.0-beta5.3**. Il progetto è indipendente e offre un’interfaccia in dieci lingue. Questa guida riguarda la versione 1.1.1 dell’overlay.

![Overlay di TeamSpeak 6 con un partecipante che parla e uno silenziato a tre livelli di trasparenza](assets/screenshots/teamspeak-6-overlay.png)

## Come collegare l’overlay a TS6

1. Apri TeamSpeak 6 sullo stesso PC ed entra in un canale vocale. Solo chi vuole vedere l’overlay deve installarlo. Non servono bot o permessi di amministrazione del server.
2. Nelle impostazioni di TeamSpeak attiva **Remote Apps** e controlla la porta. TS6 Overlay usa inizialmente la **5899**. Se utilizzi già un’app come Stream Deck, inserisci nella scheda **Applicazione** la stessa porta indicata in TeamSpeak.
3. Scarica il file EXE dalla sezione **Assets**, salvalo in una cartella permanente e avvialo. La versione per Windows include .NET. Autorizza **TS6 Overlay** quando TeamSpeak lo richiede.
4. Fai clic con il tasto destro sull’icona nell’area di notifica e apri **Settings**. Al primo avvio ogni nuova versione usa l’inglese. Scegli **Italiano** in alto e premi **Salva**.

**Spostare l’overlay.** Con le impostazioni aperte, trascina un nome sul desktop per spostare l’intero elenco. La posizione viene salvata appena rilasci il pulsante del mouse. Chiudendo le impostazioni si ripristina lo stato di blocco precedente.

Premi `Alt+T` o fai doppio clic sull’icona per mostrare o nascondere il pannello. Per riposizionarlo, seleziona **Sposta overlay**, trascina un nome e scegli **Blocca overlay**.

## Aspetto e colori

- Scegli **Solo chi parla** e disattiva **Mostra i messaggi di stato in gioco** nella scheda **Applicazione** per lasciare libero lo schermo quando nessuno parla.
- In **Overlay** puoi scegliere dimensione del carattere, allineamento, larghezza del pannello e posizione degli avatar. In **Colori** puoi cambiare il colore del testo, dell’evidenziazione e dello sfondo. Il cursore **Trasparenza delle etichette** modifica solo lo sfondo. Al 100% restano visibili nomi, bordi, avatar e icone.
- Le modifiche compaiono subito nell’anteprima e nel gioco. **Salva** lascia aperta la finestra. **Annulla** o Esc annulla solo le modifiche successive all’ultimo salvataggio.

![Impostazioni dell’overlay in italiano con anteprima e colori](assets/screenshots/it-overlay.png)

## Mostrare il nome accanto al nickname

Ogni giocatore può fare clic sul proprio nickname in TeamSpeak, selezionare la matita, inserire un nome come `Luca` nel campo **Descrizione** del client e salvare. In TS6 Overlay scegli **Nickname e nome dalla descrizione** per vedere `Nick (Luca)`. Se la descrizione è vuota, appare solo il nickname.

## Connessione e aggiornamenti

La scheda **Applicazione** raccoglie la porta di TeamSpeak, la scorciatoia da tastiera, l’avvio con Windows e il passaggio dei clic al gioco. Lo stato della connessione è visibile in fondo alla finestra.

Premi **Cerca aggiornamenti** per confrontare la tua versione con l’ultima versione stabile su GitHub. L’opzione **Cerca aggiornamenti all’avvio** è disattivata per impostazione predefinita. Se è disponibile un aggiornamento, seleziona **Apri GitHub**, scarica il nuovo EXE, chiudi la versione in uso con **Esci** e sostituisci il file. L’installazione è manuale.

![Scheda Applicazione in italiano con la porta di TeamSpeak e la ricerca degli aggiornamenti](assets/screenshots/it-application.png)

## Risoluzione dei problemi e dati locali

Se l’elenco è vuoto, verifica la porta, l’autorizzazione e il canale vocale. Se sei collegato a più server, viene usata la prima connessione. Se l’overlay non compare a schermo intero, prova la modalità finestra senza bordi.

TS6 Overlay si collega a TeamSpeak in locale tramite `127.0.0.1`, scarica gli avatar e contatta GitHub quando cerchi aggiornamenti. Non invia dati di telemetria. Impostazioni e chiave sono in `%LocalAppData%\TS6Overlay\`. Non condividere `apikey-<port>.bin`. Windows protegge la chiave tramite il tuo account utente. Dopo il passaggio alla versione 1.1.1, TeamSpeak potrebbe chiederti di autorizzare di nuovo TS6 Overlay.

**Passaggio alla versione 1.1.1.** Disattiva l’avvio automatico della versione precedente e chiudila dall’area di notifica. Per mantenere le impostazioni, prima del primo avvio copia solo `config.json` dal profilo precedente nella nuova cartella.

[Compilazione dai sorgenti (in inglese)](README.md#building-from-source)

La prima versione è stata creata con il vibe coding in Hermes Agent (OpenAI ChatGPT 6 Sol + DeepSeek v4 flash 0713). L’aggiornamento v1.1.1 è stato sviluppato in Codex con ChatGPT 6.3-Astra.

## Sostieni il progetto

Se l’overlay ti è utile e vuoi dire grazie, puoi fare una donazione. Prima di inviarla, verifica la criptovaluta e la rete.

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
