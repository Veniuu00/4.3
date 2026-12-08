# Plan — 001 Notatnik

Wejście: `konstytucja.md`, `specs/001-notatnik/spec.md`. Bez innych źródeł
decyzyjnych.

## Sprawdzenie z konstytucją
- pkt 1 (lokalny tekst): spełnia — dane trafiają do jednego pliku obok programu.
- pkt 2 (Markdown): spełnia — nagłówki `##` i treść zgodnie z decyzją 0001.
- pkt 3 (brak sieci): spełnia — nie są używane żadne usługi ani API.
- pkt 5 (standardowe możliwości): spełnia — Avalonia i .NET bez bibliotek danych.
- pkt 6 (sprawdzalne kryteria): spełnia — każdy etap wskazuje kryteria.

## Pliki
- `Notatnik.csproj`, `Program.cs`, `App.axaml`, `App.axaml.cs` — szablon aplikacji.
- `MainWindow.axaml` — pola tytułu i treści, przycisk zapisu, lista i podgląd.
- `MainWindow.axaml.cs` — zdarzenia przycisku i wyboru notatki.
- `Note.cs` — tytuł, treść, data i godzina notatki.
- `NoteFile.cs` — odczyt, zapis i kolejność wpisów w `notatki.md` w UTF-8.

## Kolejność
1. Szablon aplikacji i pliki specyfikacyjne — commit bazowy.
2. Model `Note.cs` oraz format i parser `NoteFile.cs` — K1, K2, K3, K6.
3. Układ okna z walidacją pustego tytułu — K5.
4. Połączenie zapisu i odświeżenia listy — K1, K2, K4, K8.
5. Podgląd treści po wyborze wpisu — część „Co robi” pkt 6.
6. Build i ręczne sprawdzenie kryteriów — K7.

## Poza planem
Edycja, usuwanie, wyszukiwanie, filtrowanie, synchronizacja, motywy i ustawienia
są poza zakresem.

