using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace RandomNumberC_
{
    internal class HallOfFame
    {
        private string fileName = "scores.txt";
        private List<PlayerRecord> allRecords = new List<PlayerRecord>();
        private bool _hasRecordsCache = false;

        public HallOfFame()
        {
            LoadScores();
            _hasRecordsCache = allRecords.Count > 0;
        }

        public bool HasAnyRecords()
        {
            return _hasRecordsCache;
        }

        public void LoadScores()
        {
            allRecords.Clear();
            if (!File.Exists(fileName))
            {
                _hasRecordsCache = false;
                return;
            }

            try
            {
                string[] lines = File.ReadAllLines(fileName);
                foreach (string line in lines)
                {
                    try
                    {
                        string[] parts = line.Split('|');
                        if (parts.Length == 5)
                        {
                            string name = parts[0];
                            int attempts = int.Parse(parts[1]);
                            int time = int.Parse(parts[2]);
                            Difficulty diff = (Difficulty)Enum.Parse(typeof(Difficulty), parts[3]);
                            bool isNgPlus = bool.Parse(parts[4]);
                            allRecords.Add(new PlayerRecord(name, attempts, time, diff, isNgPlus, false));
                        }
                        else if (parts.Length == 6)
                        {
                            string name = parts[0];
                            int attempts = int.Parse(parts[1]);
                            int time = int.Parse(parts[2]);
                            Difficulty diff = (Difficulty)Enum.Parse(typeof(Difficulty), parts[3]);
                            bool isNgPlus = bool.Parse(parts[4]);
                            bool isBetting = bool.Parse(parts[5]);
                            allRecords.Add(new PlayerRecord(name, attempts, time, diff, isNgPlus, isBetting));
                        }
                    }
                    catch
                    {
                        continue;
                    }
                }
            }
            catch
            {
            }
            _hasRecordsCache = allRecords.Count > 0;
        }

        public void SaveScores()
        {
            try
            {
                List<string> lines = new List<string>();
                foreach (var record in allRecords)
                {
                    lines.Add($"{record.Name}|{record.Attempts}|{record.TimeInSeconds}|{record.Difficulty}|{record.IsNewGamePlus}|{record.IsBetting}");
                }
                File.WriteAllLines(fileName, lines);
            }
            catch
            { }
        }

        public void ClearAllRecords()
        {
            allRecords.Clear();
            _hasRecordsCache = false;
            if (File.Exists(fileName))
                File.Delete(fileName);
        }

        public void AddRecord(string name, int attempts, int timeInSeconds, Difficulty difficulty, bool isNewGamePlus, bool isBetting = false)
        {
            var record = new PlayerRecord(name, attempts, timeInSeconds, difficulty, isNewGamePlus, isBetting);
            allRecords.Add(record);
            SaveScores();
            _hasRecordsCache = true;
        }

        public void ShowHallOfFame(Settings settings)
        {
            Difficulty currentDiff = Difficulty.Easy;
            bool isRunning = true;
            while (isRunning)
            {
                var loc = settings.Localizer;
                Console.Clear();
                Console.WriteLine("***************************************************************");
                Console.WriteLine(loc.HallOfFameTitle);
                Console.WriteLine("***************************************************************");
                Console.WriteLine(loc.DifficultyLabel(currentDiff));
                Console.WriteLine("***************************************************************");

                var filteredTop5 = allRecords
                    .Where(r => r.Difficulty == currentDiff)
                    .OrderBy(r => r.Attempts)
                    .ThenBy(r => r.TimeInSeconds)
                    .Take(5)
                    .ToList();

                if (filteredTop5.Count == 0)
                {
                    Console.WriteLine(loc.NoRecords);
                }
                else
                {
                    Console.WriteLine(string.Format(" {0,-4} {1,-35} {2,-10} {3,-10}",
                        loc.RankHeader, loc.PlayerHeader, loc.AttemptsHeader, loc.TimeHeader));

                    for (int i = 0; i < filteredTop5.Count; i++)
                    {
                        var record = filteredTop5[i];
                        string prefix = "";
                        if (record.IsNewGamePlus) prefix += loc.NgPlusTag;
                        if (record.IsBetting) prefix += loc.BetTag;
                        string displayName = prefix + record.Name;
                        if (displayName.Length > 35) displayName = displayName.Substring(0, 35);
                        Console.WriteLine(string.Format(" {0,-4} {1,-35} {2,-10} {3,-10}",
                            i + 1, displayName, record.Attempts, record.TimeInSeconds));
                    }
                }
                Console.WriteLine("***************************************************************");
                Console.WriteLine(loc.ShowEasy);
                Console.WriteLine(loc.ReturnToMenu);
                Console.Write(loc.SelectOption);

                string choice = Console.ReadLine();
                if (choice == "1") currentDiff = Difficulty.Easy;
                else if (choice == "2") currentDiff = Difficulty.Medium;
                else if (choice == "3") currentDiff = Difficulty.Hard;
                else if (choice == "4") isRunning = false;
                else
                {
                    Console.WriteLine(loc.InvalidChoice);
                    Console.ReadLine();
                }
            }
        }
    }
}