using System;

namespace RandomNumberC_
{
    internal class Settings
    {
        public static string Language { get; private set; } = "PL";
        public static bool IsBettingEnabled { get; private set; } = true;
        public static ILocalizer Localizer { get; private set; } = new PolishLocalizer();

        private readonly HallOfFame _hallOfFame;

        public Settings(HallOfFame hallOfFame)
        {
            _hallOfFame = hallOfFame;
        }

        public void ShowSettings()
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("*************************************************");
                Console.WriteLine(Localizer.SettingsTitle);
                Console.WriteLine("*************************************************");

                string betStatus = IsBettingEnabled ? Localizer.BettingEnabled : Localizer.BettingDisabled;

                Console.WriteLine($"{Localizer.LanguageSetting}{Language}");
                Console.WriteLine($"{Localizer.BettingMode}{betStatus}");
                Console.WriteLine(Localizer.ClearRecords);
                Console.WriteLine(Localizer.ReturnMainMenu);

                Console.WriteLine("*************************************************");
                Console.Write(Localizer.SelectOption);

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Language = (Language == "PL") ? "EN" : "PL";
                        Localizer = (Language == "PL") ? new PolishLocalizer() : new EnglishLocalizer();
                        break;
                    case "2":
                        IsBettingEnabled = !IsBettingEnabled;
                        break;
                    case "3":
                        ClearHallOfFame();
                        break;
                    case "4":
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine(Localizer.InvalidChoice);
                        Console.ReadLine();
                        break;
                }
            }
        }

        private void ClearHallOfFame()
        {
            Console.Write(Localizer.ConfirmClear);
            string confirm = Console.ReadLine()?.Trim().ToUpper();
            if (confirm == "Y" || confirm == "T")
            {
                _hallOfFame.ClearAllRecords();
                Console.WriteLine(Localizer.RecordsCleared);
            }
            else
            {
                Console.WriteLine(Localizer.Cancelled);
            }
            Console.ReadLine();
        }
    }
}