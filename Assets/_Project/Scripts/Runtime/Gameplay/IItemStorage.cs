namespace WheelOfFortune.Gameplay
{
    public interface IItemStorage
    {
        int GetCount(RewardModel item);
        void Add(RewardModel item, int amount);
    }
}
