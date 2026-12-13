using UnityEngine;

namespace WheelOfFortune.UI.Common
{
    public readonly struct RewardDisplay
    {
        public RewardDisplay(Sprite icon, int amount)
        {
            Icon = icon;
            Amount = amount;
        }

        public Sprite Icon { get; }
        public int Amount { get; }
    }
}
