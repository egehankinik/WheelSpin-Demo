using System.Collections.Generic;
using NUnit.Framework;
using WheelOfFortune.Core.Events;
using WheelOfFortune.Gameplay;
using WheelOfFortune.Gameplay.Events;
using WheelOfFortune.Presentation;
using WheelOfFortune.UI.Events;

namespace WheelOfFortune.Tests
{
    public class WheelGamePresenterTests
    {
        #region Setup

        private EventBus _events;
        private FakeGameSession _session;
        private FakeWheelGameViews _views;
        private WheelGamePresenter _presenter;

        [SetUp]
        public void SetUp()
        {
            _events = new EventBus();
            _session = new FakeGameSession();
            _views = new FakeWheelGameViews();
            _presenter = new WheelGamePresenter(_events, _session, new FakeGameConfiguration(), _views);
            _presenter.Enable();
        }

        [TearDown]
        public void TearDown()
        {
            _presenter.Disable();
        }

        #endregion

        #region Spinning

        [Test]
        public void SpinRequest_WhenTheSessionAccepts_SpinsTheWheelToTheChosenSlice()
        {
            _session.IsSpinAccepted = true;
            _session.NextSpin = new SpinResult(3, new BombSliceModel(), 0);

            _events.Publish(new SpinRequestedEvent());

            Assert.AreEqual(1, _views.Wheel.SpinCalls);
            Assert.AreEqual(3, _views.Wheel.SpunSliceIndex);
        }

        [Test]
        public void SpinRequest_WhenTheSessionRejects_DoesNotSpin()
        {
            _session.IsSpinAccepted = false;

            _events.Publish(new SpinRequestedEvent());

            Assert.AreEqual(0, _views.Wheel.SpinCalls);
        }

        [Test]
        public void BombSlice_CompletesTheSpinOnlyAfterTheBombAnimation()
        {
            _session.IsSpinAccepted = true;
            _session.NextSpin = new SpinResult(0, new BombSliceModel(), 0);
            _events.Publish(new SpinRequestedEvent());

            _views.Wheel.PendingStop();

            Assert.AreEqual(0, _session.CompleteSpinCalls);
            _views.Wheel.PendingBombHit();
            Assert.AreEqual(1, _session.CompleteSpinCalls);
        }

        [Test]
        public void RewardSlice_CompletesTheSpinOnlyAfterTheFlyAnimation()
        {
            _session.IsSpinAccepted = true;
            _session.NextSpin = new SpinResult(0, new RewardSliceModel(TestModels.Item("item"), 1), 1);
            _events.Publish(new SpinRequestedEvent());

            _views.Wheel.PendingStop();

            Assert.AreEqual(0, _session.CompleteSpinCalls);
            _views.RewardFly.PendingComplete();
            Assert.AreEqual(1, _session.CompleteSpinCalls);
        }

        [Test]
        public void InterruptedAnimation_CompletesTheSpin()
        {
            _events.Publish(new SpinAnimationInterruptedEvent());

            Assert.AreEqual(1, _session.CompleteSpinCalls);
        }

        #endregion

        #region State

        [Test]
        public void StateChange_UpdatesSpinAndExitButtonsFromTheSession()
        {
            _session.IsSpinAllowed = true;
            _session.IsLeaveAllowed = false;

            _events.Publish(new SessionStateChangedEvent(SessionState.Idle));

            Assert.IsTrue(_views.Wheel.IsSpinInteractable);
            Assert.IsFalse(_views.RewardPanel.IsExitInteractable);
        }

        [Test]
        public void ZoneChange_MovesTheZoneBar()
        {
            _events.Publish(new ZoneChangedEvent(7, null));

            Assert.AreEqual(7, _views.ZoneBar.ShownZone);
        }

        [Test]
        public void RewardsCleared_ClearsThePanel()
        {
            _events.Publish(new RewardsClearedEvent());

            Assert.AreEqual(1, _views.RewardPanel.ClearCalls);
        }

        #endregion

        #region Popups

        [Test]
        public void BombHit_OpensThePopupWithCostAndAffordability()
        {
            _events.Publish(new BombHitEvent(25, false));

            Assert.IsTrue(_views.BombPopup.IsOpen);
            Assert.AreEqual(25, _views.BombPopup.ShownReviveCost);
            Assert.IsFalse(_views.BombPopup.IsShownReviveAffordable);
        }

        [TestCase(true, false)]
        [TestCase(false, true)]
        public void ReviveRequest_ClosesThePopupOnlyWhenTheReviveSucceeds(bool isReviveAccepted, bool isPopupStillOpen)
        {
            _events.Publish(new BombHitEvent(25, true));
            _session.IsReviveAccepted = isReviveAccepted;

            _events.Publish(new ReviveRequestedEvent());

            Assert.AreEqual(isPopupStillOpen, _views.BombPopup.IsOpen);
        }

        [Test]
        public void GiveUpRequest_ClosesThePopupWhenTheSessionRestarts()
        {
            _events.Publish(new BombHitEvent(25, true));
            _session.IsGiveUpAccepted = true;

            _events.Publish(new GiveUpRequestedEvent());

            Assert.IsFalse(_views.BombPopup.IsOpen);
        }

        [Test]
        public void LeaveRequest_IsPassedToTheSession()
        {
            _events.Publish(new LeaveRequestedEvent());

            Assert.AreEqual(1, _session.LeaveCalls);
        }

        [Test]
        public void RewardsCollected_ShowsEveryRewardAndTheBalance()
        {
            var rewards = new List<CollectedReward>
            {
                new CollectedReward(TestModels.Item("item"), 2),
                new CollectedReward(TestModels.Currency("gold"), 300)
            };

            _events.Publish(new RewardsCollectedEvent(rewards, 400));

            Assert.IsTrue(_views.CollectedPopup.IsOpen);
            Assert.AreEqual(2, _views.CollectedPopup.ShownRewardCount);
            Assert.AreEqual(400, _views.CollectedPopup.ShownBalance);
        }

        [Test]
        public void RestartRequest_ClosesTheCollectedPopupWhenTheRunStarts()
        {
            _events.Publish(new RewardsCollectedEvent(new List<CollectedReward>(), 0));
            _session.IsRunStartAccepted = true;

            _events.Publish(new RestartRequestedEvent());

            Assert.IsFalse(_views.CollectedPopup.IsOpen);
        }

        [Test]
        public void Disable_StopsReactingToEvents()
        {
            _presenter.Disable();

            _events.Publish(new BombHitEvent(25, true));

            Assert.IsFalse(_views.BombPopup.IsOpen);
            _presenter.Enable();
        }

        #endregion
    }
}
