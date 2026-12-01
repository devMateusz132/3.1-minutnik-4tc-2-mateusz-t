# Minutnik

Aplikacja Avalonia (C#), która odmierza 25 minut pracy i 5 minut przerwy, liczy skończone cykle
i pokazuje ich historię z godziną zakończenia.
Zadanie 3.1, Moduł 3, lekcja „Budowa 1: co model naprawdę dostaje”.

Uruchomienie (z tego folderu):

```
dotnet run --project minutnik
```

## Pierwsza wiadomość do agenta

Zbuduj minutnik w tym projekcie Avalonia (katalog minutnik). Ma odmierzać 25 minut pracy, potem 5 minut przerwy, i liczyć skończone cykle. Obie długości mają być do zmiany w oknie. Jeden przycisk start/pauza, drugi reset. Czas widoczny jako mm:ss, licznik cykli widoczny obok. Po skończonej pracy przerwa ma ruszyć sama. Interfejs po polsku, nazwy w kodzie po angielsku, bez dodatkowych bibliotek. Cała logika wprost w pliku MainWindow.axaml.cs, bez osobnych klas pośredniczących.

## Pomiary

Agent (narzędzie): Claude Code
Model: Claude. Wszystkie obecne modele Claude (Fable 5.2, Opus 5.5, Sonnet 5.5, Haiku 5.5) mają te same limity, podane niżej.

### Tokeny pierwszej wiadomości

Zmierzona wiadomość to ta z sekcji wyżej. Wersja angielska to jej tłumaczenie.

| Wersja       | Tokeny | Znaki | Narzędzie                                   | Data       |
|--------------|--------|-------|---------------------------------------------|------------|
| po polsku    | 201    | 480   | Tokenizer Playground, tokenizer: Claude     | 2026-12-01 |
| po angielsku | 113    | 508   | Tokenizer Playground, tokenizer: Claude     | 2026-12-01 |
| po polsku    | 168    | 480   | Tokenizer Playground, tokenizer: gpt-4      | 2026-12-01 |
| po angielsku | 110    | 508   | Tokenizer Playground, tokenizer: gpt-4      | 2026-12-01 |

Po polsku wychodzi ok. 2,4 znaku na token (tokenizer Claude), po angielsku ok. 4,5.
Ta sama treść po polsku to prawie dwa razy więcej tokenów niż po angielsku.

Uwaga: tokenizer „Claude” w Tokenizer Playground to publiczna, starsza wersja tokenizera Claude.
Obecne modele mogą dzielić tekst trochę inaczej, więc to przybliżenie.

### Limity modelu

| Limit                         | Wartość         | Źródło                                                                                    | Data sprawdzenia |
|-------------------------------|-----------------|-------------------------------------------------------------------------------------------|------------------|
| Okno kontekstu                | 1 000 000 tokenów (1M) | [Anthropic: Models overview](https://platform.claude.com/docs/en/about-claude/models/overview) | 2026-12-01 |
| Maksymalna długość odpowiedzi | 128 000 tokenów (128K) | [Anthropic: Models overview](https://platform.claude.com/docs/en/about-claude/models/overview) | 2026-12-01 |

## Próba: przecinek i kropka w polu długości

System: Windows z ustawieniami polskimi (separator dziesiętny to przecinek).

| Wpisane w pole „Praca (min)” | Co się stało |
|------------------------------|--------------|
| `25,5`                       | Wartość przyjęta jako 25,5 minuty: zegar pokazuje `25:30`. Pole pokazuje jednak `26`, bo wyświetla tylko liczby całkowite, więc to, co widać w polu, nie zgadza się z zegarem. |
| `25.5`                       | Wartość odrzucona: pole wraca do poprzedniej liczby (np. z `30` zostaje `30`), zegar się nie zmienia. Aplikacja się nie wywala. |

Data próby: 2026-12-01
