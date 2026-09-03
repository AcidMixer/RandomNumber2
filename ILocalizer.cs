namespace RandomNumberC_
{
    internal interface ILocalizer
    {
        string LanguageCode { get; }

        // MainMenu
        string GameTitle { get; }
        string NewGame { get; }
        string SettingsMenuItem { get; }
        string HallOfFame { get; }
        string Exit { get; }
        string ExitWithRecords { get; }
        string SelectOption { get; }
        string InvalidChoice { get; }

        // GameMode selection
        string SelectGameMode { get; }
        string StandardMode { get; }
        string NewGamePlusMode { get; }
        string YourChoice { get; }
        string StandardModeName { get; }
        string NewGamePlusModeName { get; }
        string ModeLabel { get; }

        // Difficulty
        string SelectDifficulty { get; }
        string Easy { get; }
        string Medium { get; }
        string Hard { get; }

        // Betting
        string BetPrompt { get; }
        string BetHowMany { get; }
        string BetLost { get; }
        string BetNumberWas(int secret);
        string BetPressEnter { get; }

        // Gameplay
        string GameStarts { get; }
        string GuessNumberRange(int max);
        string Attempt(int attemptNum);
        string Congratulations { get; }
        string NumberWas(int secret);
        string AttemptsSpent(int attempts);
        string TimeSpent(int seconds);
        string EnterName { get; }
        string ResultSaved { get; }

        // Reroll
        string RerollWarning { get; }

        // Messages
        string TooHigh(int index);
        string TooLow(int index);

        // Hall of Fame
        string HallOfFameTitle { get; }
        string DifficultyLabel(Difficulty diff);
        string NoRecords { get; }
        string RankHeader { get; }
        string PlayerHeader { get; }
        string AttemptsHeader { get; }
        string TimeHeader { get; }
        string ShowEasy { get; }
        string ReturnToMenu { get; }

        // Settings screen
        string SettingsTitle { get; }
        string LanguageSetting { get; }
        string BettingMode { get; }
        string BettingEnabled { get; }
        string BettingDisabled { get; }
        string ClearRecords { get; }
        string ReturnMainMenu { get; }

        // Confirmations
        string ConfirmClear { get; }
        string ConfirmYesKey { get; }
        string RecordsCleared { get; }
        string Cancelled { get; }

        // Tags
        string NgPlusTag { get; }
        string BetTag { get; }

        // Errors
        string ErrorValidNumber { get; }
        string ErrorRange(int min, int max);
        string ErrorNameFormat { get; }
    }
}