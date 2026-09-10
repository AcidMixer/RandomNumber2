using System;
using System.Diagnostics;

namespace RandomNumberC_
{
    internal class Game
    {
        private HallOfFame _hallOfFame;
        private Random _random = new Random();
        private Settings _settings;
        public Game(HallOfFame hof, Settings settings)
        {
            _hallOfFame = hof;
            _settings = settings;
        }

        public void Start()
        {
            Console.Clear();
            var loc = _settings.Localizer;
            Console.WriteLine("***************************************************************");
            Console.WriteLine(loc.SelectGameMode);
            Console.WriteLine(loc.StandardMode);
            Console.WriteLine(loc.NewGamePlusMode);

            Console.Write(loc.YourChoice);
            int gameModeChoice = GetValidNumber(1, 2);

            Console.Clear();
            Console.WriteLine("***************************************************************");
            Console.WriteLine(loc.SelectDifficulty);
            Console.WriteLine(loc.Easy);
            Console.WriteLine(loc.Medium);
            Console.WriteLine(loc.Hard);

            Console.Write(loc.YourChoice);
            int diffChoice = GetValidNumber(1, 3);

            int maxNum = 100;
            Difficulty diffName = Difficulty.Medium;
            int ngPlusInterval = 7;

            if (diffChoice == 1)
            {
                maxNum = 50;
                diffName = Difficulty.Easy;
                ngPlusInterval = 6;
            }
            else if (diffChoice == 3)
            {
                maxNum = 250;
                diffName = Difficulty.Hard;
                ngPlusInterval = 8;
            }

            bool isNewGamePlus = (gameModeChoice == 2);

            GameMode mode = isNewGamePlus
                ? new NewGamePlusMode(maxNum, diffName, ngPlusInterval, _random, _settings)
                : new StandardGameMode(maxNum, diffName, _random, _settings);

            int maxAttemptsAllowed = 0;
            bool bettingActive = false;

            if (mode.CanUseBetting() && _settings.IsBettingEnabled)
            {
                Console.WriteLine("***************************************************************");
                Console.Write(loc.BetPrompt);
                if (GetValidNumber(0, 1) == 1)
                {
                    bettingActive = true;
                    Console.Write(loc.BetHowMany);
                    maxAttemptsAllowed = GetValidNumber(1, 999);
                }
            }

            int secret = _random.Next(1, maxNum + 1);
            int guess = 0;
            int attempts = 0;

            Stopwatch timer = new Stopwatch();
            timer.Start();

            Console.Clear();
            Console.WriteLine("***************************************************************");
            Console.WriteLine($"{loc.ModeLabel}{mode.GetModeName()}");
            Console.WriteLine(mode.GetDifficultyLabel());
            Console.WriteLine(loc.GameStarts);
            Console.WriteLine(loc.GuessNumberRange(maxNum));
            Console.WriteLine("***************************************************************");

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
            var loc = _settings.Localizer;
            Console.Write(loc.EnterName);
            string name = Console.ReadLine()?.Trim();

            while (string.IsNullOrEmpty(name) || name.Contains(" "))
            {
                Console.Write(loc.ErrorNameFormat);
                name = Console.ReadLine()?.Trim();
            }

            name = name.Replace('|', '_'); 

            if (name.Length > 20)
                name = name.Substring(0, 20);

            return name;
        }

        private int GetValidNumber(int min = int.MinValue, int max = int.MaxValue)
        {
            var loc = _settings.Localizer;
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
            var loc = _settings.Localizer;

            if (isHigh)
                Console.WriteLine(loc.TooHigh(r));
            else
                Console.WriteLine(loc.TooLow(r));
        }
    }
}