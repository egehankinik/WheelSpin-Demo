using WheelOfFortune.Core.Events;

namespace WheelOfFortune.UI.Popups
{
    public interface IBombPopupView
    {
        void Initialize(IEventBus events);
        void Show(int reviveCost, bool isReviveAffordable);
        void Close();
    }
}
