# Karta obserwacji: Budowa 1 (minutnik)

## Pierwsza wiadomość do agenta

Zbuduj minutnik w tym projekcie Avalonia. Ma odmierzać 25 minut pracy, potem 5 minut przerwy, i liczyć skończone cykle. Obie długości mają być do zmiany w oknie. Jeden przycisk start/pauza, drugi reset. Czas widoczny jako mm:ss, licznik cykli widoczny obok. Po skończonej pracy przerwa ma ruszyć sama. Interfejs po polsku, nazwy w kodzie po angielsku, bez dodatkowych bibliotek. Cała logika wprost w pliku MainWindow.axaml.cs, bez osobnych klas pośredniczących.

(Do agenta poszła wersja z dopiskiem „(katalog minutnik)” po słowie „Avalonia”.)

## Siedem zasad: ile podejść

| Zasada                                   | Poprawek |
|------------------------------------------|----------|
| 25/5 min, obie do zmiany w oknie         | 0        |
| Start/pauza + reset                      | 0        |
| Licznik skończonych cykli                | 0        |
| Przerwa startuje sama                    | 0        |
| Czas jako mm:ss                          | 0        |
| Interfejs PL, nazwy w kodzie EN          | 0        |
| Bez dodatkowych bibliotek                | 0        |

Wszystkie zasady działały od pierwszej wersji. Zegar to DispatcherTimer, więc błędu
„Call from invalid thread” nie było. Żadna zasada nie zniknęła: rozmowa miała jedną
wiadomość i jedną odpowiedź, więc nie było się w czym „rozwodnić”.

## Własną ręką: historia cykli

- Czas: 20 minut
- Najtrudniejsze: składnia – nie wiedziałem, że w napisie z $ nie może być pojedynczego „}”; kompilator zgłaszał błąd, którego nie rozumiałem.
- Błędy po drodze: nadmiarowy `}` w napisie (`{_cycles}}`), stara nazwa licznika `_cycles`
  zamiast `_completedCycles` i dopisanie linijek przed zwiększeniem licznika zamiast za nim.
  Te trzy rzeczy poprawił agent; resztę (ListBox, using, pole `_history`, dwie linijki) wpisałem sam.
