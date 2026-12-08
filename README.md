# Notatnik

Prosty lokalny notatnik zapisujący polskie notatki w pliku Markdown.

## Kryteria zachowania

1. Kiedy zapiszę notatkę z polskimi znakami, to treść i tytuł pozostają
   czytelne w polach programu i w pliku `notatki.md`.
   Sprawdzenie: zapisać tytuł „Żółć” i sprawdzić go na liście oraz w edytorze.
2. Kiedy dodam nową notatkę, to lista pokazuje ją natychmiast i umieszcza
   przed starszymi wpisami.
   Sprawdzenie: po każdym zapisaniu porównać pierwszy wpis na liście z nowym
   nagłówkiem pliku.
3. Kiedy zapisuję notatkę, to dane trafiają do lokalnego pliku bez utraty
   tekstu i bez częściowego wpisu.
   Sprawdzenie: zakończyć zapis i otworzyć `notatki.md`; nagłówek i treść muszą
   być kompletne. Decision [DO USTALENIA]: to, co dzieje się przy blokadzie
   pliku przez inną aplikację, jest zapisane w specyfikacji.
4. Kiedy tytuł jest pusty, to nie powstaje nowa notatka ani nowy wpis w pliku.
   Sprawdzenie: wyczyścić tytuł, spróbować zapisu i porównać zawartość oraz
   datę modyfikacji pliku.
5. Kiedy zamknę i ponownie uruchomię program, to wszystkie zapisane notatki
   są ponownie dostępne na liście.
   Sprawdzenie: zamknąć i uruchomić program, policzyć wpisy na liście i nagłówki
   `##` w pliku.

## Prompt rozsortowany do czterech plików

- **Konstytucja**: ustal zasady zawsze obowiązujące: lokalny tekst, Markdown,
  brak sieci i brak zależności poza zdefiniowanym projektem. Nie opisuj pojedynczej
  funkcji ani konkretnego okna.
- **Specyfikacja**: opisz cel, odbiorcę, pożądane działania, zakres tego, czego
  program nie robi, kryteria akceptacji i decyzje `[DO USTALENIA]`. Nie podawaj
  nazw klas, bibliotek ani plików z kodem.
- **Plan**: na podstawie tylko konstytucji i specyfikacji nazwij pliki, kolejność
  ich powstawania i powiązanie etapów z kryteriami. Nie powtarzaj uzasadnienia
  funkcji ani celów biznesowych.
- **Zadania**: rozbij plan na małe commity, każdy z własnym kryterium
  „gotowe, gdy”. Nie wpisuj zadań zakończonych jedynie opinią.

Plików `DECISIONS.md` nie ma w tej czteroczęściowej pętli, więc jego zawartość
łatwo miesza się ze specyfikacją i planem albo ginie. W dzienniku trzech agentów
koszt był taki sam: decyzja 0001 pojawiała się w jednym miejscu, powtarzana była
inaczej w drugim, a brakujące założenie blokowało implementację i sprawdzanie.
