using WheelOfFortune.UI.Popups;
using WheelOfFortune.UI.Rewards;
using WheelOfFortune.UI.Wheel;
using WheelOfFortune.UI.Zone;

namespace WheelOfFortune.Presentation
{
    public interface IWheelGameViews
    {
        IWheelView WheelView { get; }
        IZoneBarView ZoneBarView { get; }
        IZoneInfoView ZoneInfoView { get; }
        IRewardPanelView RewardPanelView { get; }
        IRewardFlyAnimator RewardFlyAnimator { get; }
        IBombPopupView BombPopupView { get; }
        ICollectedPopupView CollectedPopupView { get; }
    }
}
