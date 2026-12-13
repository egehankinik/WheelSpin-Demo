using System;
using UnityEngine;
using WheelOfFortune.Core.Events;

namespace WheelOfFortune.UI.Rewards
{
    public interface IRewardFlyAnimator
    {
        void Initialize(IEventBus events);
        void Play(Sprite icon, RectTransform from, RectTransform to, Action onComplete);
    }
}
