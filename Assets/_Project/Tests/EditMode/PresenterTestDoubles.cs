using System;
using System.Collections.Generic;
using UnityEngine;
using WheelOfFortune.Configuration;
using WheelOfFortune.Core.Events;
using WheelOfFortune.Data;
using WheelOfFortune.Gameplay;
using WheelOfFortune.Presentation;
using WheelOfFortune.UI.Common;
using WheelOfFortune.UI.Popups;
using WheelOfFortune.UI.Rewards;
using WheelOfFortune.UI.Wheel;
using WheelOfFortune.UI.Zone;

namespace WheelOfFortune.Tests
{
    internal sealed class FakeGameSession : IGameSession
    {
        public int CurrentZone { get; set; } = 1;
        public SessionState State { get; set; } = SessionState.Idle;
        public ZoneTypeModel CurrentZoneType { get; set; }
        public WheelModel CurrentWheel { get; set; }
        public bool IsSpinAllowed { get; set; }
        public bool IsLeaveAllowed { get; set; }
        public bool IsReviveAllowed { get; set; }
        public int CurrentReviveCost { get; set; }
        public bool IsSpinAccepted { get; set; }
        public bool IsRunStartAccepted { get; set; }
        public bool IsReviveAccepted { get; set; }
        public bool IsGiveUpAccepted { get; set; }
        public SpinResult NextSpin { get; set; }
        public int CompleteSpinCalls { get; private set; }
        public int LeaveCalls { get; private set; }

        public int GetSliceAmount(int sliceIndex)
        {
            return 0;
        }

        public bool TryStartRun()
        {
            return IsRunStartAccepted;
        }

        public bool TryBeginSpin(out SpinResult result)
        {
            result = NextSpin;
            return IsSpinAccepted;
        }

        public void CompleteSpin()
        {
            CompleteSpinCalls++;
        }

        public bool TryLeave()
        {
            LeaveCalls++;
            return IsLeaveAllowed;
        }

        public bool TryRevive()
        {
            return IsReviveAccepted;
        }

        public bool TryGiveUp()
        {
            return IsGiveUpAccepted;
        }
    }

    internal sealed class FakeGameConfiguration : IGameConfiguration
    {
        public RewardDefinition GetDefinition(RewardModel reward)
        {
            return ScriptableObject.CreateInstance<RewardDefinition>();
        }

        public WheelDefinition GetDefinition(WheelModel wheel)
        {
            return null;
        }

        public ZoneTypeDefinition GetDefinition(ZoneTypeModel zoneType)
        {
            return null;
        }

        public ZoneTypeModel GetZoneType(ZoneTypeDefinition definition)
        {
            return null;
        }

        public ZoneTypeModel GetZoneType(int zone)
        {
            return null;
        }

        public int GetNextZoneOfType(int fromZone, ZoneTypeModel zoneType)
        {
            return fromZone;
        }
    }

    internal sealed class FakeWheelView : IWheelView
    {
        public int SliceCapacity { get; set; } = 8;
        public int SpinCalls { get; private set; }
        public int SpunSliceIndex { get; private set; } = -1;
        public bool IsSpinInteractable { get; private set; }
        public Action PendingStop { get; private set; }
        public Action PendingBombHit { get; private set; }

        public void Initialize(IEventBus events)
        {
        }

        public bool CanDisplay(WheelDefinition wheel)
        {
            return true;
        }

        public void Bind(WheelDefinition wheel, Func<int, int> amountForSlice, bool isAnimated)
        {
        }

        public void Spin(int sliceIndex, Action onStopped)
        {
            SpinCalls++;
            SpunSliceIndex = sliceIndex;
            PendingStop = onStopped;
        }

        public void PlayBombHit(Action onComplete)
        {
            PendingBombHit = onComplete;
        }

        public RectTransform GetSliceIconRect(int sliceIndex)
        {
            return null;
        }

        public void SetSpinInteractable(bool isInteractable)
        {
            IsSpinInteractable = isInteractable;
        }
    }

    internal sealed class FakeZoneBarView : IZoneBarView
    {
        public int ShownZone { get; private set; }

        public void Initialize(Func<int, ZoneTypeDefinition> zoneTypeAt)
        {
        }

        public void ShowZone(int zone)
        {
            ShownZone = zone;
        }
    }

    internal sealed class FakeZoneInfoView : IZoneInfoView
    {
        public void Show(Func<ZoneTypeDefinition, int> nextZoneOfType)
        {
        }
    }

    internal sealed class FakeRewardPanelView : IRewardPanelView
    {
        public bool IsExitInteractable { get; private set; }
        public int ClearCalls { get; private set; }

        public void Initialize(IEventBus events)
        {
        }

        public void SetExitInteractable(bool isInteractable)
        {
            IsExitInteractable = isInteractable;
        }

        public RectTransform GetIconTarget(RewardDefinition reward)
        {
            return null;
        }

        public void SetAmount(RewardDefinition reward, int amount)
        {
        }

        public void Clear()
        {
            ClearCalls++;
        }
    }

    internal sealed class FakeRewardFlyAnimator : IRewardFlyAnimator
    {
        public Action PendingComplete { get; private set; }

        public void Initialize(IEventBus events)
        {
        }

        public void Play(Sprite icon, RectTransform from, RectTransform to, Action onComplete)
        {
            PendingComplete = onComplete;
        }
    }

    internal sealed class FakeBombPopupView : IBombPopupView
    {
        public bool IsOpen { get; private set; }
        public int ShownReviveCost { get; private set; }
        public bool IsShownReviveAffordable { get; private set; }

        public void Initialize(IEventBus events)
        {
        }

        public void Show(int reviveCost, bool isReviveAffordable)
        {
            IsOpen = true;
            ShownReviveCost = reviveCost;
            IsShownReviveAffordable = isReviveAffordable;
        }

        public void Close()
        {
            IsOpen = false;
        }
    }

    internal sealed class FakeCollectedPopupView : ICollectedPopupView
    {
        public bool IsOpen { get; private set; }
        public int ShownRewardCount { get; private set; }
        public int ShownBalance { get; private set; }

        public void Initialize(IEventBus events)
        {
        }

        public void Show(IReadOnlyList<RewardDisplay> rewards, int balance)
        {
            IsOpen = true;
            ShownRewardCount = rewards.Count;
            ShownBalance = balance;
        }

        public void Close()
        {
            IsOpen = false;
        }
    }

    internal sealed class FakeWheelGameViews : IWheelGameViews
    {
        public FakeWheelView Wheel { get; } = new FakeWheelView();
        public FakeZoneBarView ZoneBar { get; } = new FakeZoneBarView();
        public FakeRewardPanelView RewardPanel { get; } = new FakeRewardPanelView();
        public FakeRewardFlyAnimator RewardFly { get; } = new FakeRewardFlyAnimator();
        public FakeBombPopupView BombPopup { get; } = new FakeBombPopupView();
        public FakeCollectedPopupView CollectedPopup { get; } = new FakeCollectedPopupView();

        public IWheelView WheelView
        {
            get { return Wheel; }
        }

        public IZoneBarView ZoneBarView
        {
            get { return ZoneBar; }
        }

        public IZoneInfoView ZoneInfoView { get; } = new FakeZoneInfoView();

        public IRewardPanelView RewardPanelView
        {
            get { return RewardPanel; }
        }

        public IRewardFlyAnimator RewardFlyAnimator
        {
            get { return RewardFly; }
        }

        public IBombPopupView BombPopupView
        {
            get { return BombPopup; }
        }

        public ICollectedPopupView CollectedPopupView
        {
            get { return CollectedPopup; }
        }
    }
}
