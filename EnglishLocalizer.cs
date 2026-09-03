namespace RandomNumberC_
{
    internal class EnglishLocalizer : ILocalizer
    {
        public string LanguageCode => "EN";

        public string GameTitle => "           GAME: GUESS THE NUMBER             ";
        public string NewGame => " 1. New Game";
        public string SettingsMenuItem => " 2. Settings";
        public string HallOfFame => " 3. Hall of Fame";
        public string Exit => " 3. Exit";
        public string ExitWithRecords => " 4. Exit";
        public string SelectOption => " Select an option: ";
        public string InvalidChoice => " Invalid choice! Press Enter.";

        public string SelectGameMode => " Select game mode:";
        public string StandardMode => " 1. Standard (Guess the Number)";
        public string NewGamePlusMode => " 2. New Game Plus (Number rerolls every few turns)";
        public string YourChoice => " Your choice: ";
        public string StandardModeName => "Standard";
        public string NewGamePlusModeName => "New Game Plus";
        public string ModeLabel => " Mode: ";
        public string SelectDifficulty => " Select difficulty:";
        public string Easy => " 1. Easy (1-50)";
        public string Medium => " 2. Medium (1-100)";
        public string Hard => " 3. Hard (1-250)";

        public string BetPrompt => " Want to bet on the number of tries? (1 - Yes, 0 - No): ";
        public string BetHowMany => " How many tries will it take you?: ";
        public string BetLost => "\n>>> You lost your bet! No more chances. <<<";
        public string BetNumberWas(int secret) => $" The number was: {secret}";
        public string BetPressEnter => " Press Enter to exit.";

        public string GameStarts => "             THE GAME STARTS NOW!            ";
        public string GuessNumberRange(int max) => $"   Guess a number from 1 to {max}";
        public string Attempt(int attemptNum) => $" Attempt #{attemptNum}. Enter a number: ";
        public string Congratulations => "\n*** CONGRATULATIONS! YOU GUESSED IT! ***";
        public string NumberWas(int secret) => $" Number: {secret}";
        public string AttemptsSpent(int attempts) => $" Attempts spent: {attempts}";
        public string TimeSpent(int seconds) => $" Time spent: {seconds} sec.";
        public string EnterName => " Enter your name (no spaces): ";
        public string ResultSaved => " Result saved! Press Enter.";

        public string RerollWarning => "\n [!] WARNING! The number has been rerolled! [!]";

        private readonly string[] _tooHigh = { "Too much!", "Aim lower.", "You exaggerated, gimme less.", "The number is too big.", "Go down a bit." };
        private readonly string[] _tooLow = { "Not enough!", "Aim higher.", "Need a larger number.", "The number is too small.", "Give me more!" };

        public string TooHigh(int index) => $" -> {_tooHigh[index]}";
        public string TooLow(int index) => $" -> {_tooLow[index]}";

        public string HallOfFameTitle => "                 HALL OF FAME                  ";
        public string DifficultyLabel(Difficulty diff)
        {
            return diff switch
            {
                Difficulty.Easy => " Difficulty: Easy (1-50)",
                Difficulty.Medium => " Difficulty: Medium (1-100)",
                Difficulty.Hard => " Difficulty: Hard (1-250)",
                _ => $" Difficulty: {diff}"
            };
        }
        public string NoRecords => "  No records for this difficulty!";
        public string RankHeader => "#";
        public string PlayerHeader => "Player";
        public string AttemptsHeader => "Attempts";
        public string TimeHeader => "Time (s)";
        public string ShowEasy => " 1. Show Easy | 2. Show Medium | 3. Show Hard";
        public string ReturnToMenu => " 4. Return to Main Menu";

        public string SettingsTitle => "                   SETTINGS                    ";
        public string LanguageSetting => "1. Game Language: ";
        public string BettingMode => "2. Betting Mode: ";
        public string BettingEnabled => "Enabled";
        public string BettingDisabled => "Disabled";
        public string ClearRecords => "3. Clear Hall of Fame records";
        public string ReturnMainMenu => "4. Return to Main Menu";

        public string ConfirmClear => "Are you sure you want to clear all records? (Y/N): ";
        public string ConfirmYesKey => "Y";
        public string RecordsCleared => "Records have been cleared! Press Enter.";
        public string Cancelled => "Cancelled. Press Enter.";

        public string NgPlusTag => "[NG+] ";
        public string BetTag => "[BET] ";

        public string ErrorValidNumber => " Error! Please enter a valid number: ";
        public string ErrorRange(int min, int max) => $" Error! Enter a number between {min} and {max}: ";
        public string ErrorNameFormat => " Error! Name cannot be empty or contain spaces: ";
    }
}