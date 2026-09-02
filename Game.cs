using System;
using System.Diagnostics;

namespace RandomNumberC_
{
    internal class Game
    {
        private HallOfFame _hallOfFame;
        private Random _random = new Random();

        public Game(HallOfFame hof)
        {
            _hallOfFame = hof;
        }

        public void Start()
        {
            Console.Clear();
            var loc = Settings.Localizer;
            Console.WriteLine("*************************************************");
            Console.WriteLine(loc.SelectGameMode);
            Console.WriteLine(loc.StandardMode);
            Console.WriteLine(loc.NewGamePlusMode);

            int gameModeChoice = 0;
            while (gameModeChoice != 1 && gameModeChoice != 2)
            {
                Console.Write(loc.YourChoice);
                gameModeChoice = GetValidNumber();
                if (gameModeChoice != 1 && gameModeChoice != 2)
                {
                    Console.WriteLine(loc.InvalidChoice);
                }
            }

            Console.Clear();
            Console.WriteLine("*************************************************");
            Console.WriteLine(loc.SelectDifficulty);
            Console.WriteLine(loc.Easy);
            Console.WriteLine(loc.Medium);
            Console.WriteLine(loc.Hard);

            int diffChoice = 0;
            while (diffChoice < 1 || diffChoice > 3)
            {
                Console.Write(loc.YourChoice);
                diffChoice = GetValidNumber();
                if (diffChoice < 1 || diffChoice > 3)
                {
                    Console.WriteLine(loc.InvalidChoice);
                }
            }

            int maxNum = 100;
            string diffName = "Medium";
            int ngPlusInterval = 7;

            if (diffChoice == 1) { maxNum = 50; diffName = "Easy"; ngPlusInterval = 6; }
            else if (diffChoice == 3) { maxNum = 250; diffName = "Hard"; ngPlusInterval = 8; }

            bool isNewGamePlus = (gameModeChoice == 2);
            bool isPL = loc.LanguageCode == "PL";

            GameMode mode = isNewGamePlus
                ? new NewGamePlusMode(maxNum, diffName, isPL, ngPlusInterval)
                : new StandardGameMode(maxNum, diffName, isPL);

            int maxAttemptsAllowed = 0;
            bool bettingActive = false;

            if (mode.CanUseBetting() && Settings.IsBettingEnabled)
            {
                Console.WriteLine("*************************************************");
                Console.Write(loc.BetPrompt);
                if (GetValidNumber(0, 1) == 1)
                {
                    bettingActive = true;
                    Console.Write(loc.BetHowMany);
                    maxAttemptsAllowed = GetValidNumber(1, maxNum);
                }
            }

            int secret = _random.Next(1, maxNum + 1);
            int guess = 0;
            int attempts = 0;

            Stopwatch timer = new Stopwatch();
            timer.Start();

            Console.Clear();
            Console.WriteLine("*************************************************");
            Console.WriteLine(loc.GameStarts);
            Console.WriteLine(loc.GuessNumberRange(maxNum));
            Console.WriteLine("*************************************************");

            while (guess != secret)
            {
                attempts++;

                if (bettingActive && attempts > maxAttemptsAllowed)
                {
                    timer.Stop();
                    Console.WriteLine(loc.BetLost);
                    Console.WriteLine(loc.BetNumberWas(secret));
                    Console.WriteLine(loc.BetPressEnter);
                    Console.ReadLine();
                    return;
                }

                secret = mode.CheckAndMaybeReroll(secret, attempts);

                Console.Write(loc.Attempt(attempts));
                guess = GetValidNumber(1, maxNum);

                if (guess == secret)
                {
                    timer.Stop();
                    int timeSpent = (int)Math.Round(timer.Elapsed.TotalSeconds);

                    Console.WriteLine(loc.Congratulations);
                    Console.WriteLine(loc.NumberWas(secret));
                    Console.WriteLine(loc.AttemptsSpent(attempts));
                    Console.WriteLine(loc.TimeSpent(timeSpent));

                    string playerName = GetValidName();

                    _hallOfFame.AddRecord(playerName, attempts, timeSpent, diffName, isNewGamePlus, bettingActive);

                    Console.WriteLine(loc.ResultSaved);
                    Console.ReadLine();
                }
                else
                {
                    PrintRandomMessage(guess > secret);
                }
            }
        }

        private string GetValidName()
        {
            var loc = Settings.Localizer;

            Console.Write(loc.EnterName);
            string name = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(name))
            {
                name = "Unknown";
            }

            name = name.Replace(' ', '_');

            return name;
        }

        private int GetValidNumber(int min = int.MinValue, int max = int.MaxValue)
        {
            var loc = Settings.Localizer;
            int number;

            while (true)
            {
                string input = Console.ReadLine();

                if (!int.TryParse(input, out number))
                {
                    Console.Write(loc.ErrorValidNumber);
                    continue;
                }

                if (number < min || number > max)
                {
                    Console.Write(loc.ErrorRange(min, max));
                    continue;
                }

                return number;
            }
        }

        private void PrintRandomMessage(bool isHigh)
        {
            int r = _random.Next(0, 5);
            var loc = Settings.Localizer;

            if (isHigh)
                Console.WriteLine(loc.TooHigh(r));
            else
                Console.WriteLine(loc.TooLow(r));
        }
    }
}