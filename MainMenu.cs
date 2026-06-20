using System;

namespace RandomNumberC_
{
    internal class MainMenu
    {
        private Settings settingsMenu = new Settings();
        private HallOfFame hallOfFame = new HallOfFame();

        public void Show()
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("*************************************************");
                Console.WriteLine(Settings.Language == "PL" ? "            GRA: ZGADNIJ LICZBĘ               " : "           GAME: GUESS THE NUMBER             ");
                Console.WriteLine("*************************************************");

                Console.WriteLine(Settings.Language == "PL" ? " 1. Nowa gra" : " 1. New Game");
                Console.WriteLine(Settings.Language == "PL" ? " 2. Ustawienia" : " 2. Settings");

                bool hasRecords = hallOfFame.HasAnyRecords();

                if (hasRecords)
                {
                    Console.WriteLine(" 3. Hall of Fame");
                    Console.WriteLine(Settings.Language == "PL" ? " 4. Wyjście" : " 4. Exit");
                }
                else
                {
                    Console.WriteLine(Settings.Language == "PL" ? " 3. Wyjście" : " 3. Exit");
                }

                Console.WriteLine("*************************************************");
                Console.Write(Settings.Language == "PL" ? " Wybierz opcję: " : " Select an option: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Game game = new Game(hallOfFame);
                    game.Start();
                }
                else if (choice == "2")
                {
                    settingsMenu.ShowSettings();
                }
                else if (hasRecords && choice == "3")
                {
                    hallOfFame.ShowHallOfFame();
                }
                else if ((hasRecords && choice == "4") || (!hasRecords && choice == "3"))
                {
                    isRunning = false;
                }
                else
                {
                    Console.WriteLine(Settings.Language == "PL" ? " Nieprawidłowy wybór! Naciśnij Enter." : " Invalid choice! Press Enter.");
                    Console.ReadLine();
                }
            }
        }
    }
}