using System;

namespace RandomNumberC_
{
    internal class NewGamePlusMode : GameMode
    {
        private int rerollInterval;

        public NewGamePlusMode(int maxNum, string diffName, bool isPL, int rerollInterval) : base(maxNum, diffName, isPL)
        {
            this.rerollInterval = rerollInterval;
        }

        public override int CheckAndMaybeReroll(int secret, int attempts)
        {
            if (attempts > 1 && attempts % rerollInterval == 0)
            {
                secret = random.Next(1, maxNum + 1);
                Console.WriteLine(Settings.Localizer.RerollWarning);
            }
            return secret;
        }

        public override string GetModeName() => isPL ? "Nowa gra plus" : "New Game Plus";
    }
}