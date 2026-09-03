using System;

namespace RandomNumberC_
{
        internal abstract class GameMode
        {
            protected int maxNum;
            protected string diffName;
            protected Random random;
            protected Settings settings;

            public GameMode(int maxNum, string diffName, Random random, Settings settings)
            {
                this.maxNum = maxNum;
                this.diffName = diffName;
                this.random = random;
                this.settings = settings;
            }
            public abstract int CheckAndMaybeReroll(int secret, int attempts);

            public virtual bool CanUseBetting() => false;

            public abstract string GetModeName();
        }
}
