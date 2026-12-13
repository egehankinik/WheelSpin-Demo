namespace WheelOfFortune.Gameplay
{
    public interface ISpinOutcomeReceiver
    {
        void GrantReward(RewardModel reward, int amount);
        void HitBomb();
    }
}
