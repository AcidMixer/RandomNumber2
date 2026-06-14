using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace RandomNumberC_
{
    internal class PlayerRecord
    {
        // Автосвойства (Properties)
        public string Name { get; set; }
        public int Attempts { get; set; }
        public int TimeInSeconds { get; set; }
        public string Difficulty { get; set; }
        public bool IsNewGamePlus { get; set; }

        // Конструктор: нужен, чтобы удобно создавать запись одной строчкой кода
        public PlayerRecord(string name, int attempts, int timeInSeconds, string difficulty, bool isNewGamePlus)
        {
            Name = name;
            Attempts = attempts;
            TimeInSeconds = timeInSeconds;
            Difficulty = difficulty;
            IsNewGamePlus = isNewGamePlus;
        }
    }
}
