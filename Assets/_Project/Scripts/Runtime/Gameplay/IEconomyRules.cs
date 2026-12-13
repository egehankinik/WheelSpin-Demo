namespace WheelOfFortune.Gameplay
{
    public interface IEconomyRules
    {
        CurrencyRewardModel ReviveCurrency { get; }
        int ReviveCost { get; }
    }
}
