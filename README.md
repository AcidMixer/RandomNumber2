# RandomNumberC#

## ✨ Funkcjonalności

### 1. Menu Główne i Ustawienia (Settings)
Gra posiada interaktywne menu początkowe z sekcją ustawień, w której gracz może:
- Zmienić język interfejsu (PL / EN).
- Włączyć lub wyłączyć tryb zakładu (domyślnie włączony).
- Usunąć wszystkie rekordy z Hall of Fame (wymaga potwierdzenia `T`/`N` w wersji PL lub `Y`/`N` w wersji EN — pytanie wyświetla się w aktualnie wybranym języku).
*Aktualne ustawienia są na bieżąco widoczne na ekranie.*

### 2. Tryby Gry
Przed rozpoczęciem rozgrywki gracz wybiera jeden z dwóch trybów oraz poziom trudności:
- **Gra standardowa:** Klasyczne zgadywanie wylosowanej liczby.
  - Łatwy (1-50)
  - Średni (1-100)
  - Trudny (1-250)
- **Nowa Gra Plus (NG+):** Utrudniony tryb, w którym wylosowana liczba ulega zmianie (przelosowaniu) co określoną liczbę prób (co 6 dla łatwego, 7 dla średniego, 8 dla trudnego). W tym trybie zakłady są wyłączone.

### 3. Tryb Zakładu (Betting)
Jeśli zakłady są włączone w ustawieniach (i gracz wybrał tryb standardowy), gra przed wylosowaniem liczby zapyta, w ilu próbach gracz planuje odgadnąć wynik. Przekroczenie zadeklarowanej liczby prób skutkuje natychmiastową przegraną.

### 4. Hall of Fame (Lista Rekordów)
Gra zapisuje najlepsze wyniki w pliku `scores.txt`.
- Tablica jest podzielona na poziomy trudności (możliwość przełączania widoku).
- Zapisywane dane: Imię gracza, Liczba prób, Czas gry (w sekundach).
- **Sortowanie:** Podwójne. W pierwszej kolejności decyduje najmniejsza liczba prób. W przypadku remisu wyżej znajduje się gracz, który ukończył grę w krótszym czasie.
- Gracze, którzy ukończyli grę w trybie **Nowa Gra Plus**, są wyróżnieni specjalnym tagiem `[NG+]` przy imieniu.
- Gracze, którzy ukończyli grę na tryb zakładu, są dodatkowo wyróżnieni tagiem `[BET]` (`[ZAKŁAD]` w wersji PL) przy imieniu.
- Opcja podglądu Hall of Fame jest ukryta w menu głównym, dopóki nie zostanie rozegrana co najmniej jedna gra.

## 🚀 Jak uruchomić grę?

1. Sklonuj repozytorium na swój dysk.
2. Otwórz plik rozwiązania (np. `.sln`) w programie **Visual Studio**.
3. Upewnij się, że projekt jest ustawiony jako startowy.
4. Skompiluj i uruchom projekt (skrót `F5` lub przycisk "Start").
5. Zostanie otwarte okno konsoli. Zaleca się nie zmieniać jego rozmiaru drastycznie, aby zachować formatowanie tabel.

## ⌨️ Sterowanie
- Nawigacja po menu odbywa się poprzez wpisywanie odpowiednich cyfr na klawiaturze numerycznej i zatwierdzanie klawiszem `Enter`.
- Gra posiada wbudowane zabezpieczenia przed wprowadzeniem nieprawidłowych danych (np. wpisanie liter zamiast cyfr nie powoduje "wysypania" się programu).
