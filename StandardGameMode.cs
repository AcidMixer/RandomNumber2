using System;

namespace RandomNumberC_
{
    internal class StandardGameMode : GameMode
    {
        public StandardGameMode(int maxNum, Difficulty diffName, Random random, Settings settings) : base(maxNum, diffName, random, settings) 
        { 
        }

        public override int CheckAndMaybeReroll(int secret, int attempts)
        {
            return secret;
        }

        public override bool CanUseBetting() => true;

        public override string GetModeName() => Settings.Localizer.StandardModeName;
    }
}
