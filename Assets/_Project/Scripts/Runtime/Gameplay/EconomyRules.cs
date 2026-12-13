using System;

namespace WheelOfFortune.Gameplay
{
    public sealed class EconomyRules : IEconomyRules
    {
        public EconomyRules(CurrencyRewardModel reviveCurrency, int reviveCost)
        {
            if (reviveCurrency == null)
            {
                throw new ArgumentNullException(nameof(reviveCurrency));
            }

            if (reviveCost < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(reviveCost));
            }

            ReviveCurrency = reviveCurrency;
            ReviveCost = reviveCost;
        }

        public CurrencyRewardModel ReviveCurrency { get; }
        public int ReviveCost { get; }
    }
}
