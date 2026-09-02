namespace RandomNumberC_
{
    internal class StandardGameMode : GameMode
    {
        public StandardGameMode(int maxNum, string diffName, bool isPL) : base(maxNum, diffName, isPL) { }

        public override int CheckAndMaybeReroll(int secret, int attempts)
        {
            return secret;
        }

        public override bool CanUseBetting() => true;

        public override string GetModeName() => isPL ? "Standardowa" : "Standard";
    }
}
