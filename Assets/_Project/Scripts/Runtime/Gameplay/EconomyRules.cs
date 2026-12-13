using System;

namespace WheelOfFortune.Gameplay
{
    public sealed class EconomyRules : IEconomyRules
    {
        public EconomyRules(CurrencyRewardModel reviveCurrency, int baseReviveCost, float reviveCostMultiplier)
        {
            if (reviveCurrency == null)
            {
                throw new ArgumentNullException(nameof(reviveCurrency));
            }

            if (baseReviveCost < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(baseReviveCost));
            }

            if (reviveCostMultiplier < 1f)
            {
                throw new ArgumentOutOfRangeException(nameof(reviveCostMultiplier), "Revive cost must not get cheaper.");
            }

            ReviveCurrency = reviveCurrency;
            BaseReviveCost = baseReviveCost;
            ReviveCostMultiplier = reviveCostMultiplier;
        }

        public CurrencyRewardModel ReviveCurrency { get; }
        public int BaseReviveCost { get; }
        public float ReviveCostMultiplier { get; }

        public int GetReviveCost(int revivesUsedThisRun)
        {
            if (revivesUsedThisRun < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(revivesUsedThisRun));
            }

            var cost = BaseReviveCost * Math.Pow(ReviveCostMultiplier, revivesUsedThisRun);
            if (cost >= int.MaxValue)
            {
                return int.MaxValue;
            }

            return (int)Math.Round(cost, MidpointRounding.AwayFromZero);
        }
    }
}
