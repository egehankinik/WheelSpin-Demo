using UnityEngine;
using WheelOfFortune.Core.Events;
using WheelOfFortune.Data;

namespace WheelOfFortune.UI.Rewards
{
    public interface IRewardPanelView
    {
        void Initialize(IEventBus events);
        void SetExitInteractable(bool isInteractable);
        RectTransform GetIconTarget(RewardDefinition reward);
        void SetAmount(RewardDefinition reward, int amount);
        void Clear();
    }
}
