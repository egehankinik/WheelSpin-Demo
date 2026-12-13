using System.Collections.Generic;
using WheelOfFortune.Core.Events;
using WheelOfFortune.UI.Common;

namespace WheelOfFortune.UI.Popups
{
    public interface ICollectedPopupView
    {
        void Initialize(IEventBus events);
        void Show(IReadOnlyList<RewardDisplay> rewards, int balance);
        void Close();
    }
}
