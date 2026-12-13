namespace WheelOfFortune.Gameplay
{
    public interface IWallet
    {
        int GetBalance(CurrencyRewardModel currency);
        void Add(CurrencyRewardModel currency, int amount);
        bool TrySpend(CurrencyRewardModel currency, int amount);
    }
}
