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

        public HallOfFame()
        {
            LoadScores();
        }

        public bool HasAnyRecords()
        {
            LoadScores();
            return allRecords.Count > 0;
        }

        public void LoadScores()
        {
            allRecords.Clear();
            if (!File.Exists(fileName)) return;

            try
            {
                string[] lines = File.ReadAllLines(fileName);
                foreach (string line in lines)
                {
                    string[] parts = line.Split(' ');
                    if (parts.Length == 5)
                    {
                        string name = parts[0];
                        int attempts = int.Parse(parts[1]);
                        int time = int.Parse(parts[2]);
                        string diff = parts[3];
                        bool isNgPlus = bool.Parse(parts[4]);

                        allRecords.Add(new PlayerRecord(name, attempts, time, diff, isNgPlus));
                    }
                }
            }
            catch
            { }
        }

        public void SaveScores()
        {
            try
            {
                List<string> lines = new List<string>();
                foreach (var record in allRecords)
                {
                    lines.Add($"{record.Name} {record.Attempts} {record.TimeInSeconds} {record.Difficulty} {record.IsNewGamePlus}");
                }
                File.WriteAllLines(fileName, lines);
            }
            catch
            { }
        }

        public void AddRecord(string name, int attempts, int timeInSeconds, string difficulty, bool isNewGamePlus)
        {
            allRecords.Add(new PlayerRecord(name, attempts, timeInSeconds, difficulty, isNewGamePlus));
            SaveScores();
        }

        public void ShowHallOfFame()
        {
            string currentDiff = "Easy";
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("*************************************************");
                Console.WriteLine("                 HALL OF FAME                  ");
                Console.WriteLine("*************************************************");

                string diffTitle = currentDiff;
                if (Settings.Language == "PL")
                {
                    if (currentDiff == "Easy") diffTitle = "Łatwy (1-50)";
                    if (currentDiff == "Medium") diffTitle = "Średni (1-100)";
                    if (currentDiff == "Hard") diffTitle = "Trudny (1-250)";
                }
                else
                {
                    if (currentDiff == "Easy") diffTitle = "Easy (1-50)";
                    if (currentDiff == "Medium") diffTitle = "Medium (1-100)";
                    if (currentDiff == "Hard") diffTitle = "Hard (1-250)";
                }

                Console.WriteLine(Settings.Language == "PL" ? $" Poziom: {diffTitle}" : $" Difficulty: {diffTitle}");
                Console.WriteLine("*************************************************");

                var filteredTop5 = allRecords
                    .Where(r => r.Difficulty == currentDiff)
                    .OrderBy(r => r.Attempts)
                    .ThenBy(r => r.TimeInSeconds)
                    .Take(5)
                    .ToList();

                if (filteredTop5.Count == 0)
                {
                    Console.WriteLine(Settings.Language == "PL" ? "  Brak rekordów dla tego poziomu!" : "  No records for this difficulty!");
                }
                else
                {
                    if (Settings.Language == "PL")
                        Console.WriteLine(string.Format(" {0,-4} {1,-15} {2,-10} {3,-10}", "#", "Gracz", "Próby", "Czas (s)"));
                    else
                        Console.WriteLine(string.Format(" {0,-4} {1,-15} {2,-10} {3,-10}", "#", "Player", "Attempts", "Time (s)"));

                    for (int i = 0; i < filteredTop5.Count; i++)
                    {
                        var record = filteredTop5[i];

                        string displayName = record.IsNewGamePlus ? $"[NG+] {record.Name}" : record.Name;

                        Console.WriteLine(string.Format(" {0,-4} {1,-15} {2,-10} {3,-10}",
                            i + 1, displayName, record.Attempts, record.TimeInSeconds));
                    }
                }

                Console.WriteLine("*************************************************");
                if (Settings.Language == "PL")
                {
                    Console.WriteLine(" 1. Poziom Łatwy | 2. Poziom Średni | 3. Poziom Trudny");
                    Console.WriteLine(" 4. Powrót do menu głównego");
                    Console.Write(" Wybierz opcję: ");
                }
                else
                {
                    Console.WriteLine(" 1. Show Easy | 2. Show Medium | 3. Show Hard");
                    Console.WriteLine(" 4. Return to Main Menu");
                    Console.Write(" Select an option: ");
                }

                string choice = Console.ReadLine();

                if (choice == "1") currentDiff = "Easy";
                else if (choice == "2") currentDiff = "Medium";
                else if (choice == "3") currentDiff = "Hard";
                else if (choice == "4") isRunning = false;
            }
        }
    }
}
