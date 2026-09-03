namespace RandomNumberC_
{
    internal class PlayerRecord
    {
        public string Name { get; private set; }
        public int Attempts { get; private set; }
        public int TimeInSeconds { get; private set; }
        public Difficulty Difficulty { get; private set; }
        public bool IsNewGamePlus { get; private set; }
        public bool IsBetting { get; private set; }
        public PlayerRecord(string name, int attempts, int timeInSeconds, Difficulty difficulty, bool isNewGamePlus, bool isBetting = false)
        {
            Name = name;
            Attempts = attempts;
            TimeInSeconds = timeInSeconds;
            Difficulty = difficulty;
            IsNewGamePlus = isNewGamePlus;
            IsBetting = isBetting;
        }
    }
}
