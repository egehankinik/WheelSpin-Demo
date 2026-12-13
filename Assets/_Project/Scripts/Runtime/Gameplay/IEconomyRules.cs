namespace WheelOfFortune.Gameplay
{
    public interface IEconomyRules
    {
        CurrencyRewardModel ReviveCurrency { get; }
        int GetReviveCost(int revivesUsedThisRun);
    }
}
