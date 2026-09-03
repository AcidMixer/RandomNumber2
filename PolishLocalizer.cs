namespace RandomNumberC_
{
    internal class PolishLocalizer : ILocalizer
    {
        public string LanguageCode => "PL";

        public string GameTitle => "            GRA: ZGADNIJ LICZBĘ               ";
        public string NewGame => " 1. Nowa gra";
        public string SettingsMenuItem => " 2. Ustawienia";
        public string HallOfFame => " 3. Hall of Fame";
        public string Exit => " 3. Wyjście";
        public string ExitWithRecords => " 4. Wyjście";
        public string SelectOption => " Wybierz opcję: ";
        public string InvalidChoice => " Nieprawidłowy wybór! Naciśnij Enter.";

        public string SelectGameMode => " Wybierz tryb gry:";
        public string StandardMode => " 1. Standardowa (Zgadnij liczbę)";
        public string NewGamePlusMode => " 2. Nowa gra plus (Liczba zmienia się co kilka tur)";
        public string YourChoice => " Twój wybór: ";
        public string StandardModeName => "Standardowa";
        public string NewGamePlusModeName => "Nowa gra plus";
        public string ModeLabel => " Tryb: ";
        public string SelectDifficulty => " Wybierz poziom trudności:";
        public string Easy => " 1. Łatwy (1-50)";
        public string Medium => " 2. Średni (1-100)";
        public string Hard => " 3. Trudny (1-250)";

        public string BetPrompt => " Chcesz założyć się o liczbę prób? (1 - Tak, 0 - Nie): ";
        public string BetHowMany => " W ilu próbach zgadniesz?: ";
        public string BetLost => "\n>>> Przegrałeś zakład! Brak szans. <<<";
        public string BetNumberWas(int secret) => $" Wylosowana liczba to: {secret}";
        public string BetPressEnter => " Naciśnij Enter, aby wyjść.";

        public string GameStarts => "             GRA SIĘ ROZPOCZYNA!             ";
        public string GuessNumberRange(int max) => $"   Zgadnij liczbę od 1 do {max}";
        public string Attempt(int attemptNum) => $" Próba #{attemptNum}. Podaj liczbę: ";
        public string Congratulations => "\n*** GRATULACJE! ZGADŁEŚ! ***";
        public string NumberWas(int secret) => $" Liczba: {secret}";
        public string AttemptsSpent(int attempts) => $" Zużyte próby: {attempts}";
        public string TimeSpent(int seconds) => $" Czas gry: {seconds} sek.";
        public string EnterName => " Podaj swoje imię (bez spacji): ";
        public string ResultSaved => " Wynik zapisany! Naciśnij Enter.";

        public string RerollWarning => "\n [!] UWAGA! Liczba została przelosowana! [!]";

        private readonly string[] _tooHigh = { "Za dużo!", "Celuj niżej.", "Przesadziłeś, podaj mniejszą.", "Liczba jest za duża.", "Zejdź trochę w dół." };
        private readonly string[] _tooLow = { "Za mało!", "Celuj wyżej.", "Potrzeba większej liczby.", "Liczba jest za mała.", "Daj więcej!" };

        public string TooHigh(int index) => $" -> {_tooHigh[index]}";
        public string TooLow(int index) => $" -> {_tooLow[index]}";

        public string HallOfFameTitle => "                 HALL OF FAME                  ";
        public string DifficultyLabel(Difficulty diff)
        {
            return diff switch
            {
                Difficulty.Easy => " Poziom: Łatwy (1-50)",
                Difficulty.Medium => " Poziom: Średni (1-100)",
                Difficulty.Hard => " Poziom: Trudny (1-250)",
                _ => $" Poziom: {diff}"
            };
        }
        public string NoRecords => "  Brak rekordów dla tego poziomu!";
        public string RankHeader => "#";
        public string PlayerHeader => "Gracz";
        public string AttemptsHeader => "Próby";
        public string TimeHeader => "Czas (s)";
        public string ShowEasy => " 1. Poziom Łatwy | 2. Poziom Średni | 3. Poziom Trudny";
        public string ReturnToMenu => " 4. Powrót do menu głównego";

        public string SettingsTitle => "                  USTAWIENIA                   ";
        public string LanguageSetting => "1. Język gry: ";
        public string BettingMode => "2. Tryb zakładu: ";
        public string BettingEnabled => "Włączony";
        public string BettingDisabled => "Wyłączony";
        public string ClearRecords => "3. Wyczyść listę rekordów (Hall of Fame)";
        public string ReturnMainMenu => "4. Powrót do menu głównego";

        public string ConfirmClear => "Czy na pewno chcesz usunąć wszystkie rekordy? (T/N): ";
        public string ConfirmYesKey => "T";
        public string RecordsCleared => "Rekordy zostały usunięte! Naciśnij Enter.";
        public string Cancelled => "Anulowano. Naciśnij Enter.";

        public string NgPlusTag => "[NG+] ";
        public string BetTag => "[ZAKŁAD] ";

        public string ErrorValidNumber => " Błąd! Wprowadź poprawną liczbę: ";
        public string ErrorRange(int min, int max) => $" Błąd! Podaj liczbę z zakresu {min}-{max}: ";
        public string ErrorNameFormat => " Błąd! Imię nie może być puste ani zawierać spacji: ";
    }
}