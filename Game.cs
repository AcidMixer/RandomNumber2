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
            bool isPL = Settings.Language == "PL";

            Console.WriteLine("*************************************************");
            Console.WriteLine(isPL ? " Wybierz tryb gry:" : " Select game mode:");
            Console.WriteLine(isPL ? " 1. Standardowa (Zgadnij liczbę 1)" : " 1. Standard (Guess the Number 1)");
            Console.WriteLine(isPL ? " 2. Nowa gra plus (Liczba zmienia się co kilka tur)" : " 2. New Game Plus (Number rerolls every few turns)");

            int gameMode = 0;
            while (gameMode != 1 && gameMode != 2)
            {
                Console.Write(isPL ? " Twój wybór: " : " Your choice: ");
                gameMode = GetValidNumber();
                if (gameMode != 1 && gameMode != 2)
                {
                    Console.WriteLine(isPL ? " Nieprawidłowy wybór! Wybierz 1 lub 2." : " Invalid choice! Select 1 or 2.");
                }
            }

            bool isNewGamePlus = (gameMode == 2);

            Console.Clear();
            Console.WriteLine("*************************************************");
            Console.WriteLine(isPL ? " Wybierz poziom trudności:" : " Select difficulty:");
            Console.WriteLine(isPL ? " 1. Łatwy (1-50)" : " 1. Easy (1-50)");
            Console.WriteLine(isPL ? " 2. Średni (1-100)" : " 2. Medium (1-100)");
            Console.WriteLine(isPL ? " 3. Trudny (1-250)" : " 3. Hard (1-250)");

            int diffChoice = 0;
            while (diffChoice < 1 || diffChoice > 3)
            {
                Console.Write(isPL ? " Twój wybór: " : " Your choice: ");
                diffChoice = GetValidNumber();
                if (diffChoice < 1 || diffChoice > 3)
                {
                    Console.WriteLine(isPL ? " Nieprawidłowy wybór! Wybierz 1, 2 lub 3." : " Invalid choice! Select 1, 2 or 3.");
                }
            }

            int maxNum = 100;
            string diffName = "Medium";
            int ngPlusInterval = 7;

            if (diffChoice == 1) { maxNum = 50; diffName = "Easy"; ngPlusInterval = 6; }
            else if (diffChoice == 3) { maxNum = 250; diffName = "Hard"; ngPlusInterval = 8; }

            int maxAttemptsAllowed = 0;
            bool bettingActive = false;

            if (!isNewGamePlus && Settings.IsBettingEnabled)
            {
                Console.WriteLine("*************************************************");
                Console.Write(isPL ? " Chcesz założyć się o liczbę prób? (1 - Tak, 0 - Nie): " : " Want to bet on the number of tries? (1 - Yes, 0 - No): ");
                if (GetValidNumber(0, 1) == 1)
                {
                    bettingActive = true;
                    Console.Write(isPL ? " W ilu próbach zgadniesz?: " : " How many tries will it take you?: ");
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
            Console.WriteLine(isPL ? "             GRA SIĘ ROZPOCZYNA!             " : "             THE GAME STARTS NOW!            ");
            Console.WriteLine(isPL ? $"   Zgadnij liczbę od 1 do {maxNum}" : $"   Guess a number from 1 to {maxNum}");
            Console.WriteLine("*************************************************");

            while (guess != secret)
            {
                attempts++;

                if (bettingActive && attempts > maxAttemptsAllowed)
                {
                    timer.Stop();
                    Console.WriteLine(isPL ? "\n>>> Przegrałeś zakład! Brak szans. <<<" : "\n>>> You lost your bet! No more chances. <<<");
                    Console.WriteLine(isPL ? $" Wylosowana liczba to: {secret}" : $" The number was: {secret}");
                    Console.WriteLine(isPL ? " Naciśnij Enter, aby wyjść." : " Press Enter to exit.");
                    Console.ReadLine();
                    return;
                }

                if (isNewGamePlus && attempts > 1 && (attempts - 1) % ngPlusInterval == 0)
                {
                    secret = _random.Next(1, maxNum + 1);
                    Console.WriteLine(isPL ? "\n [!] UWAGA! Liczba została przelosowana! [!]" : "\n [!] WARNING! The number has been rerolled! [!]");
                }

                Console.Write(isPL ? $" Próba #{attempts}. Podaj liczbę: " : $" Attempt #{attempts}. Enter a number: ");
                guess = GetValidNumber(1, maxNum);

                if (guess == secret)
                {
                    timer.Stop();
                    int timeSpent = (int)timer.Elapsed.TotalSeconds;

                    Console.WriteLine(isPL ? "\n*** GRATULACJE! ZGADŁEŚ! ***" : "\n*** CONGRATULATIONS! YOU GUESSED IT! ***");
                    Console.WriteLine(isPL ? $" Liczba: {secret}" : $" Number: {secret}");
                    Console.WriteLine(isPL ? $" Zużyte próby: {attempts}" : $" Attempts spent: {attempts}");
                    Console.WriteLine(isPL ? $" Czas gry: {timeSpent} sek." : $" Time spent: {timeSpent} sec.");

                    Console.Write(isPL ? " Podaj swoje imię (bez spacji): " : " Enter your name (no spaces): ");
                    string playerName = Console.ReadLine()?.Trim();
                    if (string.IsNullOrEmpty(playerName)) playerName = "Unknown";

                    _hallOfFame.AddRecord(playerName, attempts, timeSpent, diffName, isNewGamePlus);

                    Console.WriteLine(isPL ? " Wynik zapisany! Naciśnij Enter." : " Result saved! Press Enter.");
                    Console.ReadLine();
                }
                else
                {

                    PrintRandomMessage(guess > secret, isPL);
                }
            }
        }

        private int GetValidNumber(int min = int.MinValue, int max = int.MaxValue)
        {
            bool isPL = Settings.Language == "PL";
            int number;

            while (true)
            {
                string input = Console.ReadLine();

                if (!int.TryParse(input, out number))
                {
                    Console.Write(isPL ? " Błąd! Wprowadź poprawną liczbę: " : " Error! Please enter a valid number: ");
                    continue;
                }

                if (number < min || number > max)
                {
                    Console.Write(isPL
                        ? $" Błąd! Podaj liczbę z zakresu {min}-{max}: "
                        : $" Error! Enter a number between {min} and {max}: ");
                    continue;
                }

                return number;
            }
        }

        private void PrintRandomMessage(bool isHigh, bool isPL)
        {
            int r = _random.Next(0, 5);

            if (isHigh)
            {
                if (isPL)
                {
                    string[] msgs = { "Za dużo!", "Celuj niżej.", "Przesadziłeś, podaj mniejszą.", "Liczba jest za duża.", "Zejdź trochę w dół." };
                    Console.WriteLine($" -> {msgs[r]}");
                }
                else
                {
                    string[] msgs = { "Too much!", "Aim lower.", "You exaggerated, gimme less.", "The number is too big.", "Go down a bit." };
                    Console.WriteLine($" -> {msgs[r]}");
                }
            }
            else
            {
                if (isPL)
                {
                    string[] msgs = { "Za mało!", "Celuj wyżej.", "Potrzeba większej liczby.", "Liczba jest za mała.", "Daj więcej!" };
                    Console.WriteLine($" -> {msgs[r]}");
                }
                else
                {
                    string[] msgs = { "Not enough!", "Aim higher.", "Need a larger number.", "The number is too small.", "Give me more!" };
                    Console.WriteLine($" -> {msgs[r]}");
                }
            }
        }
    }
}