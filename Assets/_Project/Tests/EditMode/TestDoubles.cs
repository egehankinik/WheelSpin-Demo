using System.Collections.Generic;
using WheelOfFortune.Gameplay;

namespace WheelOfFortune.Tests
{
    internal sealed class FixedRandomProvider : IRandomProvider
    {
        public int NextValue { get; set; }

        public int Range(int minInclusive, int maxExclusive)
        {
            return NextValue;
        }
    }

    internal sealed class FakeWallet : IWallet
    {
        private readonly Dictionary<CurrencyRewardModel, int> _balances = new Dictionary<CurrencyRewardModel, int>();

        public void SetBalance(CurrencyRewardModel currency, int balance)
        {
            _balances[currency] = balance;
        }

        public int GetBalance(CurrencyRewardModel currency)
        {
            if (_balances.TryGetValue(currency, out var balance))
            {
                return balance;
            }

            return currency.StartingBalance;
        }

        public void Add(CurrencyRewardModel currency, int amount)
        {
            _balances[currency] = GetBalance(currency) + amount;
        }

        public bool TrySpend(CurrencyRewardModel currency, int amount)
        {
            var balance = GetBalance(currency);
            if (balance < amount)
            {
                return false;
            }

            _balances[currency] = balance - amount;
            return true;
        }
    }

    internal sealed class FakeItemStorage : IItemStorage
    {
        private readonly Dictionary<ItemRewardModel, int> _counts = new Dictionary<ItemRewardModel, int>();

        public int GetCount(ItemRewardModel item)
        {
            if (_counts.TryGetValue(item, out var count))
            {
                return count;
            }

            return 0;
        }

        public void Add(ItemRewardModel item, int amount)
        {
            _counts[item] = GetCount(item) + amount;
        }
    }

    internal sealed class StubZoneRules : IZoneRules
    {
        private readonly ZoneTypeModel _zoneType;

        public StubZoneRules(ZoneTypeModel zoneType)
        {
            _zoneType = zoneType;
        }

        public bool IsLeaveAllowedEverywhere { get; set; }

        public bool CanLeaveFrom(ZoneTypeModel zoneType)
        {
            return IsLeaveAllowedEverywhere;
        }

        public ZoneTypeModel GetZoneType(int zone)
        {
            return _zoneType;
        }

        public WheelModel GetWheel(int zone)
        {
            return _zoneType.GetWheel(zone);
        }

        public int GetNextZoneOfType(int fromZone, ZoneTypeModel zoneType)
        {
            return fromZone;
        }

        public int GetScaledAmount(int baseAmount, int zone)
        {
            return baseAmount * zone;
        }
    }

    internal sealed class StubEconomyRules : IEconomyRules
    {
        private readonly int _reviveCost;

        public StubEconomyRules(CurrencyRewardModel reviveCurrency, int reviveCost)
        {
            ReviveCurrency = reviveCurrency;
            _reviveCost = reviveCost;
        }

        public CurrencyRewardModel ReviveCurrency { get; }

        public int GetReviveCost(int revivesUsedThisRun)
        {
            return _reviveCost;
        }
    }

    internal static class TestModels
    {
        public static ItemRewardModel Item(string id)
        {
            return new ItemRewardModel(id);
        }

        public static CurrencyRewardModel Currency(string id, int startingBalance = 0)
        {
            return new CurrencyRewardModel(id, startingBalance);
        }

        public static WheelModel Wheel(params SliceModel[] slices)
        {
            return new WheelModel(slices);
        }

        public static ZoneTypeModel ZoneType(int interval, bool isSafe, params WheelTierModel[] tiers)
        {
            return new ZoneTypeModel(interval, isSafe, tiers);
        }
    }
}
