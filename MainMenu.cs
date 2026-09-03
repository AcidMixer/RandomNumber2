using System;

namespace RandomNumberC_
{
    internal class MainMenu
    {
        private HallOfFame hallOfFame = new HallOfFame();
        private Settings settingsMenu;

        public MainMenu()
        {
            settingsMenu = new Settings(hallOfFame);
        }

        public void Show()
        {
            bool isRunning = true;
            while (isRunning)
            {
                var loc = settingsMenu.Localizer;
                Console.Clear();
                Console.WriteLine("***************************************************************");
                Console.WriteLine(loc.GameTitle);
                Console.WriteLine("***************************************************************");
                Console.WriteLine(loc.NewGame);
                Console.WriteLine(loc.SettingsMenuItem);

                bool hasRecords = hallOfFame.HasAnyRecords();
                if (hasRecords)
                {
                    Console.WriteLine(loc.HallOfFame);
                    Console.WriteLine(loc.ExitWithRecords);
                }
                else
                {
                    Console.WriteLine(loc.Exit);
                }
                Console.WriteLine("***************************************************************");
                Console.Write(loc.SelectOption);

                string choice = Console.ReadLine();
                if (choice == "1")
                {
                    Game game = new Game(hallOfFame, settingsMenu);
                    game.Start();
                }
                else if (choice == "2")
                {
                    settingsMenu.ShowSettings();
                }
                else if (hasRecords && choice == "3")
                {
                    hallOfFame.ShowHallOfFame(settingsMenu);
                }
                else if ((hasRecords && choice == "4") || (!hasRecords && choice == "3"))
                {
                    isRunning = false;
                }
                else
                {
                    Console.WriteLine(loc.InvalidChoice);
                    Console.ReadLine();
                }
            }
        }
    }
}