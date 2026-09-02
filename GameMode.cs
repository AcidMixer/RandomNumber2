using System;

namespace RandomNumberC_
{
        internal abstract class GameMode
        {
            protected int maxNum;
            protected string diffName;
            protected Random random = new Random();
            protected bool isPL;

            public GameMode(int maxNum, string diffName, bool isPL)
            {
                this.maxNum = maxNum;
                this.diffName = diffName;
                this.isPL = isPL;
            }
            public abstract int CheckAndMaybeReroll(int secret, int attempts);

            public virtual bool CanUseBetting() => false;

            public abstract string GetModeName();
        }
}
