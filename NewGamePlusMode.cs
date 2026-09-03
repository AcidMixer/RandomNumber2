using System;

namespace RandomNumberC_
{
    internal class NewGamePlusMode : GameMode
    {
        private int rerollInterval;

        public NewGamePlusMode(int maxNum, string diffName, int rerollInterval, Random random, Settings settings) 
            : base(maxNum, diffName, random, settings)
        {
            this.rerollInterval = rerollInterval;
        }

        public override int CheckAndMaybeReroll(int secret, int attempts)
        {
            if (attempts > 1 && (attempts - 1) % rerollInterval == 0)
            {
                int newSecret;
                do
                {
                    newSecret = random.Next(1, maxNum + 1);
                } while (newSecret == secret);
                secret = newSecret;
                Console.WriteLine(settings.Localizer.RerollWarning);
            }
            return secret;
        }

        public override string GetModeName() => settings.Localizer.NewGamePlusModeName;
    }
}