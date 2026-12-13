using System;

namespace WheelOfFortune.Gameplay
{
    public sealed class RewardSliceModel : SliceModel
    {
        public RewardSliceModel(RewardModel reward, int baseAmount)
        {
            if (baseAmount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(baseAmount));
            }

            Reward = reward ?? throw new ArgumentNullException(nameof(reward));
            BaseAmount = baseAmount;
        }

        public RewardModel Reward { get; }
        public int BaseAmount { get; }

        public override int GetAmount(IZoneRules rules, int zone)
        {
            return rules.GetScaledAmount(BaseAmount, zone);
        }

        public override void Resolve(ISpinOutcomeReceiver receiver, int amount)
        {
            receiver.GrantReward(Reward, amount);
        }
    }
}
