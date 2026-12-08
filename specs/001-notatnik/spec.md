# 001 — Notatnik: zapis i przegląd notatek

## Cel
Jedna osoba chce szybko zapisac krótkie myśli i przeczytać je bezpośrednio
po ponownym uruchomieniu programu, bez otwierania osobnego edytora.

## Dla kogo
Dla użytkownika zapisującego kilka krótkich notatek dziennie po polsku na jednym
komputerze z systemem Windows.

## Co robi
1. Pokazuje jedno pole na tytuł i jedno pole na treść notatki.
2. Pokazuje przycisk zapisu, który jest aktywny dopiero po wpisaniu tytułu.
3. Zapisuje notatkę do `notatki.md` obok programu i umieszcza ją przed starszymi
   wpisami.
4. Po zapisie od razu pokazuje nową notatkę na górze listy.
5. Wczytuje wszystkie poprawne wpisy z `notatki.md` po uruchomieniu programu.
6. Po wyborze notatki na liście pokazuje jej pełną treść.

## Czego nie robi
- Nie wyszukuje ani nie filtruje notatek.
- Nie edytuje i nie usuwa istniejących notatek.
- Nie tworzy kont, nie synchronizuje danych i nie używa internetu.
- Nie oferuje motywów ani innych ustawień.

## Kryteria akceptacji
K1. Kiedy zapiszę notatkę o tytule „Zakupy” i treści „mleko”, to nowy wpis ma
    nagłówek `## <RRRR-MM-DD> <GG:MM> — Zakupy` i linię `mleko` pod nim.
    Sprawdzenie: otworzyć `notatki.md` w edytorze i porównać format wpisu.
K2. Kiedy zapiszę pięć notatek, to plik zawiera pięć nagłówków zaczynających się
    od `##` i najnowszy wpis jest pierwszy od góry.
    Sprawdzenie: policzyć nagłówki i porównać kolejność wpisów.
K3. Kiedy zapiszę tytuł „Żółć”, to tytuł jest widoczny poprawnie w pliku i na
    liście, bez błędnego kodowania znaków.
    Sprawdzenie: otworzyć plik i sprawdzić tekst na liście.
K4. Kiedy zamknę i ponownie uruchomię program, to lista zawiera tyle samo
    notatek, ile jest nagłówków `##` w `notatki.md`.
    Sprawdzenie: policzyć oba źródła i porównać liczby.
K5. Kiedy tytuł jest pusty, to przycisk zapisu jest nieaktywny, a próba zapisu
    nie zmienia `notatki.md`.
    Sprawdzenie: kliknąć przycisk lub nacisnąć jego skrót i porównać datę
    modyfikacji pliku.
K6. Kiedy `notatki.md` nie istnieje, to program uruchamia się z pustą listą i
    tworzy plik dopiero po pierwszym udanym zapisie.
    Sprawdzenie: usunąć plik, uruchomić program, a potem sprawdzić zapis.
K7. Kiedy uruchomię polecenie `dotnet build`, to kompilacja kończy się bez
    błędów.
    Sprawdzenie: odczytać wynik polecenia.
K8. Kiedy `notatki.md` jest zablokowany przez inną aplikację w chwili zapisu,
    to program nie zmienia pliku i pokazuje komunikat o nieudanym zapisaniu.
    Sprawdzenie: otworzyć plik z blokadą zapisu, spróbować zapisać notatkę i
    porównać zawartość pliku.

## Do ustalenia
- Brak otwartych pytań. Nieprawidłowe linie poza wpisami są ignorowane podczas
  odczytu i nie są nadpisywane przy następnym zapisaniu.

