# Nakładka TeamSpeak 6 na Windows

[English](README.md) · [Русский](README.ru.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · **Polski** · [简体中文](README.zh-CN.md) · [Español](README.es.md) · [Italiano](README.it.md) · [Português (Brasil)](README.pt-BR.md) · [Türkçe](README.tr.md)

**Sprawdź, kto mówi na TeamSpeaku, bez wychodzenia z gry.** Nakładka pokazuje uczestników bieżącego kanału głosowego. Każda mówiąca osoba ma pogrubiony pseudonim i kolorową ramkę. Osobne czerwone ikony oznaczają wyciszony mikrofon i wyłączony dźwięk.

**[Pobierz najnowszą wersję na Windows x64](https://github.com/eliora90/Overlay-TeamSpeak-6/releases/latest)** · [Licencja MIT](LICENSE)

Nakładka działa w systemach Windows 10 i 11 x64 z klientem **TeamSpeak 6.0.0-beta5.3**. Ten niezależny projekt obsługuje dziesięć języków. Instrukcja dotyczy wersji 1.1.1 nakładki.

![Mówiący uczestnik i wyciszony gracz przy trzech poziomach przezroczystości tła](assets/screenshots/teamspeak-6-overlay.png)

## Jak uruchomić nakładkę TS6

1. Na tym samym komputerze uruchom TeamSpeak 6 i dołącz do kanału głosowego. Nakładkę instalują tylko osoby, które chcą ją widzieć. Nie potrzebujesz bota ani uprawnień administratora serwera.
2. W ustawieniach TeamSpeak włącz dostęp w sekcji **Remote Apps** i sprawdź port. Domyślna wartość w TS6 Overlay to **5899**. Jeśli korzystasz już ze Stream Deck, wpisz na karcie **Aplikacja** ten sam port, który jest ustawiony w TeamSpeak.
3. Pobierz plik EXE z sekcji **Assets**, zapisz go w stałym folderze i uruchom. Pakiet zawiera .NET. Gdy TeamSpeak wyświetli prośbę o dostęp, zezwól aplikacji **TS6 Overlay** na połączenie.
4. Kliknij prawym przyciskiem myszy ikonę w zasobniku systemowym i wybierz **Settings**. Każda nowa wersja uruchamia się najpierw po angielsku. U góry wybierz **Polski** i kliknij **Zapisz**.

**Przenoszenie nakładki.** Przy otwartych ustawieniach przeciągnij dowolny pseudonim na pulpicie, aby przesunąć całą listę. Po zwolnieniu przycisku myszy pozycja zapisze się automatycznie. Po zamknięciu ustawień wróci poprzedni tryb blokady.

Skrót `Alt+T` lub dwukrotne kliknięcie ikony pokazuje i ukrywa panel. Aby go przenieść, wybierz **Przesuń nakładkę**, przeciągnij pasek z pseudonimem i wybierz **Zablokuj nakładkę**.

## Wygląd i kolory

- Wybierz **Tylko osoby mówiące** i wyłącz **Pokaż komunikaty o stanie w grze** na karcie **Aplikacja**, aby podczas ciszy nic nie zasłaniało gry.
- Na karcie **Nakładka** ustaw rozmiar czcionki, wyrównanie, szerokość panelu i położenie awatarów. W sekcji **Kolory** zmienisz kolory tekstu, wyróżnienia i tła. Suwak **Przezroczystość etykiet** zmienia tylko tło. Przy 100% nadal widać pseudonimy, ramki, awatary i ikony.
- Efekty od razu widać w podglądzie i na ekranie gry. Po kliknięciu **Zapisz** okno pozostaje otwarte. **Anuluj** lub Esc cofa tylko zmiany od ostatniego zapisu.

![Polskie ustawienia nakładki, podgląd i wybór kolorów](assets/screenshots/pl-overlay.png)

## Imię obok pseudonimu

W TeamSpeak każdy gracz może kliknąć swój pseudonim, wybrać ołówek i wpisać imię, np. `Ola`, w polu **Opis** klienta. Po zapisaniu danych wybierz w TS6 Overlay opcję **Pseudonim i imię z opisu**. Zobaczysz `Nick (Ola)`. Gdy pole jest puste, pozostaje sam pseudonim.

## Połączenie i aktualizacje

Na karcie **Aplikacja** skonfigurujesz port, skrót klawiszowy, uruchamianie wraz z Windows i przekazywanie kliknięć do gry. Stan połączenia widać u dołu okna.

Kliknij **Sprawdź aktualizacje**, aby porównać wersję z najnowszym stabilnym wydaniem w serwisie GitHub. Opcja **Sprawdzaj aktualizacje przy uruchomieniu** jest domyślnie wyłączona. Jeśli pojawi się nowa wersja, wybierz **Otwórz GitHub**, pobierz plik EXE, zamknij starą wersję poleceniem **Zakończ** i zastąp plik. Instalacja odbywa się ręcznie.

![Karta Aplikacja z portem TeamSpeak i sprawdzaniem aktualizacji po polsku](assets/screenshots/pl-application.png)

## Rozwiązywanie problemów i dane lokalne

Jeśli lista jest pusta, sprawdź port, uprawnienia i kanał. Przy wielu połączeniach TS6 Overlay używa pierwszego. W razie problemów z pełnym ekranem wypróbuj tryb okna bez ramek.

Połączenie z TeamSpeak odbywa się lokalnie przez `127.0.0.1`. TS6 Overlay pobiera awatary i łączy się z GitHubem podczas sprawdzania aktualizacji. Nie wysyła telemetrii. Ustawienia i klucz są w folderze `%LocalAppData%\TS6Overlay\`. Nie udostępniaj pliku `apikey-<port>.bin`. System Windows chroni klucz na koncie użytkownika. Po aktualizacji do wersji 1.1.1 TeamSpeak może ponownie poprosić o zgodę na dostęp dla TS6 Overlay.

**Przejście na wersję 1.1.1.** Wyłącz automatyczne uruchamianie starej wersji i zamknij ją z poziomu zasobnika systemowego. Aby zachować ustawienia, przed pierwszym uruchomieniem skopiuj ze starego profilu do nowego folderu tylko plik `config.json`.

[Kompilacja ze źródeł (po angielsku)](README.md#building-from-source)

Pierwsza wersja powstała metodą vibe codingu w Hermes Agent (OpenAI ChatGPT 6 Sol + DeepSeek v4 flash 0713). Aktualizację v1.1.1 przygotowano w Codex z użyciem ChatGPT 6.3-Astra.

## Wesprzyj projekt

Jeśli nakładka Ci się przydaje i chcesz podziękować za jej rozwój, możesz przekazać darowiznę. Przed wysłaniem sprawdź kryptowalutę i sieć.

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
