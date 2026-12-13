using System;

namespace WheelOfFortune.Gameplay
{
    public abstract class RewardModel
    {
        protected RewardModel(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                throw new ArgumentException("Reward id is required.", nameof(id));
            }

            Id = id;
        }

        public string Id { get; }

        public abstract void Bank(IWallet wallet, IItemStorage items, int amount);
    }
}
