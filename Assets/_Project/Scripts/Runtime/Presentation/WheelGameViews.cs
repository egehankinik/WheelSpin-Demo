using System;
using UnityEngine;
using WheelOfFortune.UI.Popups;
using WheelOfFortune.UI.Rewards;
using WheelOfFortune.UI.Wheel;
using WheelOfFortune.UI.Zone;

namespace WheelOfFortune.Presentation
{
    [Serializable]
    public sealed class WheelGameViews : IWheelGameViews
    {
        [SerializeField] private WheelViewMono _wheelView;
        [SerializeField] private ZoneBarViewMono _zoneBarView;
        [SerializeField] private ZoneInfoViewMono _zoneInfoView;
        [SerializeField] private RewardPanelViewMono _rewardPanelView;
        [SerializeField] private RewardFlyAnimatorMono _rewardFlyAnimator;
        [SerializeField] private BombPopupViewMono _bombPopupView;
        [SerializeField] private CollectedPopupViewMono _collectedPopupView;

        public WheelViewMono WheelViewMono
        {
            get { return _wheelView; }
        }

        public IWheelView WheelView
        {
            get { return _wheelView; }
        }

        public IZoneBarView ZoneBarView
        {
            get { return _zoneBarView; }
        }

        public IZoneInfoView ZoneInfoView
        {
            get { return _zoneInfoView; }
        }

        public IRewardPanelView RewardPanelView
        {
            get { return _rewardPanelView; }
        }

        public IRewardFlyAnimator RewardFlyAnimator
        {
            get { return _rewardFlyAnimator; }
        }

        public IBombPopupView BombPopupView
        {
            get { return _bombPopupView; }
        }

        public ICollectedPopupView CollectedPopupView
        {
            get { return _collectedPopupView; }
        }
    }
}
