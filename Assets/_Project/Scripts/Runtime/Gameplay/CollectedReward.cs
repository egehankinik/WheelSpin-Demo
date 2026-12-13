namespace WheelOfFortune.Gameplay
{
    public readonly struct CollectedReward
    {
        public CollectedReward(RewardModel reward, int amount)
        {
            Reward = reward;
            Amount = amount;
        }

        public RewardModel Reward { get; }
        public int Amount { get; }
    }
}
