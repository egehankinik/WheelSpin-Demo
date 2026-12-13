using System;
using System.Collections.Generic;
using WheelOfFortune.Core.Events;
using WheelOfFortune.Gameplay.Events;

namespace WheelOfFortune.Gameplay
{
    public sealed class GameSession : IGameSession
    {
        #region Fields

        private readonly IZoneRules _rules;
        private readonly IEconomyRules _economy;
        private readonly IRandomProvider _random;
        private readonly IWallet _wallet;
        private readonly IItemStorage _items;
        private readonly IEventBus _events;
        private readonly SpinOutcomeReceiver _outcomeReceiver;
        private SpinResult _pendingResult;
        private int _revivesUsedThisRun;

        #endregion

        public GameSession(IZoneRules rules, IEconomyRules economy, IRandomProvider random, IWallet wallet, IItemStorage items, IEventBus events)
        {
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
            _economy = economy ?? throw new ArgumentNullException(nameof(economy));
            _random = random ?? throw new ArgumentNullException(nameof(random));
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            _items = items ?? throw new ArgumentNullException(nameof(items));
            _events = events ?? throw new ArgumentNullException(nameof(events));
            Inventory = new RewardInventory(_events);
            _outcomeReceiver = new SpinOutcomeReceiver(this);
        }

        #region Properties

        public RewardInventory Inventory { get; }
        public int CurrentZone { get; private set; }
        public SessionState State { get; private set; }

        public ZoneTypeModel CurrentZoneType
        {
            get { return _rules.GetZoneType(CurrentZone); }
        }

        public WheelModel CurrentWheel
        {
            get { return _rules.GetWheel(CurrentZone); }
        }

        public bool IsRunStartAllowed
        {
            get { return State == SessionState.NotStarted || State == SessionState.Collected; }
        }

        public bool IsSpinAllowed
        {
            get { return State == SessionState.Idle; }
        }

        public bool IsLeaveAllowed
        {
            get { return State == SessionState.Idle && _rules.CanLeaveFrom(CurrentZoneType); }
        }

        public int CurrentReviveCost
        {
            get { return _economy.GetReviveCost(_revivesUsedThisRun); }
        }

        public bool IsReviveAllowed
        {
            get { return State == SessionState.Lost && _wallet.GetBalance(_economy.ReviveCurrency) >= CurrentReviveCost; }
        }

        #endregion

        #region Public Methods

        public int GetSliceAmount(int sliceIndex)
        {
            return CurrentWheel.Slices[sliceIndex].GetAmount(_rules, CurrentZone);
        }

        public bool TryStartRun()
        {
            if (!IsRunStartAllowed)
            {
                return false;
            }

            BeginRun();
            return true;
        }

        public bool TryBeginSpin(out SpinResult result)
        {
            result = default;
            if (!IsSpinAllowed)
            {
                return false;
            }

            var wheel = CurrentWheel;
            var index = _random.Range(0, wheel.SliceCount);
            _pendingResult = new SpinResult(index, wheel.Slices[index], GetSliceAmount(index));
            result = _pendingResult;
            SetState(SessionState.Spinning);
            return true;
        }

        public void CompleteSpin()
        {
            if (State != SessionState.Spinning)
            {
                return;
            }

            _pendingResult.Slice.Resolve(_outcomeReceiver, _pendingResult.Amount);
            if (State != SessionState.Spinning)
            {
                return;
            }

            SetZone(CurrentZone + 1);
            SetState(SessionState.Idle);
        }

        public bool TryLeave()
        {
            if (!IsLeaveAllowed)
            {
                return false;
            }

            var collectedRewards = new List<CollectedReward>(Inventory.Rewards.Count);
            foreach (var reward in Inventory.Rewards)
            {
                var amount = Inventory.GetAmount(reward);
                reward.Bank(_wallet, _items, amount);
                collectedRewards.Add(new CollectedReward(reward, amount));
            }

            SetState(SessionState.Collected);
            _events.Publish(new RewardsCollectedEvent(collectedRewards, _wallet.GetBalance(_economy.ReviveCurrency)));
            return true;
        }

        public bool TryRevive()
        {
            if (!IsReviveAllowed || !_wallet.TrySpend(_economy.ReviveCurrency, CurrentReviveCost))
            {
                return false;
            }

            _revivesUsedThisRun++;

            SetZone(CurrentZone + 1);
            SetState(SessionState.Idle);
            return true;
        }

        public bool TryGiveUp()
        {
            if (State != SessionState.Lost)
            {
                return false;
            }

            BeginRun();
            return true;
        }

        #endregion

        #region Private Methods

        private void HitBomb()
        {
            SetState(SessionState.Lost);
            _events.Publish(new BombHitEvent(CurrentReviveCost, IsReviveAllowed));
        }

        private void BeginRun()
        {
            Inventory.Clear();
            _revivesUsedThisRun = 0;
            SetZone(1);
            SetState(SessionState.Idle);
        }

        private void SetZone(int zone)
        {
            CurrentZone = zone;
            _events.Publish(new ZoneChangedEvent(CurrentZone, CurrentZoneType));
        }

        private void SetState(SessionState state)
        {
            State = state;
            _events.Publish(new SessionStateChangedEvent(State));
        }

        #endregion

        #region Nested Types

        private sealed class SpinOutcomeReceiver : ISpinOutcomeReceiver
        {
            private readonly GameSession _session;

            public SpinOutcomeReceiver(GameSession session)
            {
                _session = session;
            }

            public void GrantReward(RewardModel reward, int amount)
            {
                _session.Inventory.Add(reward, amount);
            }

            public void HitBomb()
            {
                _session.HitBomb();
            }
        }

        #endregion
    }
}
