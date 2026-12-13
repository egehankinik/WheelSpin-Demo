namespace WheelOfFortune.Gameplay
{
    public sealed class ItemRewardModel : RewardModel
    {
        public ItemRewardModel(string id) : base(id)
        {
        }

        public override void Bank(IWallet wallet, IItemStorage items, int amount)
        {
            items.Add(this, amount);
        }
    }
}
