using System;

namespace WheelOfFortune.Gameplay
{
    public sealed class CurrencyRewardModel : RewardModel
    {
        public CurrencyRewardModel(string id, int startingBalance) : base(id)
        {
            if (startingBalance < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(startingBalance));
            }

            StartingBalance = startingBalance;
        }

        public int StartingBalance { get; }

        public override void Bank(IWallet wallet, IItemStorage items, int amount)
        {
            wallet.Add(this, amount);
        }
    }
}
