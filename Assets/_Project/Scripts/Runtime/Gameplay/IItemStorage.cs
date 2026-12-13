namespace WheelOfFortune.Gameplay
{
    public interface IItemStorage
    {
        int GetCount(ItemRewardModel item);
        void Add(ItemRewardModel item, int amount);
    }
}
