using System;
using UnityEngine;
using WheelOfFortune.Core.Events;
using WheelOfFortune.Data;

namespace WheelOfFortune.UI.Wheel
{
    public interface IWheelView
    {
        int SliceCapacity { get; }

        void Initialize(IEventBus events);
        bool CanDisplay(WheelDefinition wheel);
        void Bind(WheelDefinition wheel, Func<int, int> amountForSlice, bool isAnimated);
        void Spin(int sliceIndex, Action onStopped);
        void PlayBombHit(Action onComplete);
        RectTransform GetSliceIconRect(int sliceIndex);
        void SetSpinInteractable(bool isInteractable);
    }
}
