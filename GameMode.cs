using System;

namespace RandomNumberC_
{
        internal abstract class GameMode
        {
        private readonly int maxNum;
        private readonly Difficulty diffName;
        private readonly Random random;
        private readonly Settings settings;

        protected int MaxNum => maxNum;
        protected Difficulty DiffName => diffName;
        protected Random Random => random;
        protected Settings Settings => settings;

        public GameMode(int maxNum, Difficulty diffName, Random random, Settings settings)
        {
            this.maxNum = maxNum;
            this.diffName = diffName;
            this.random = random;
            this.settings = settings;
        }
            public abstract int CheckAndMaybeReroll(int secret, int attempts);

            public virtual bool CanUseBetting() => false;

            public abstract string GetModeName();
            public string GetDifficultyLabel() => Settings.Localizer.DifficultyLabel(DiffName);
        }
}
