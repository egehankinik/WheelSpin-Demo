using System;
using NUnit.Framework;
using WheelOfFortune.Gameplay;

namespace WheelOfFortune.Tests
{
    public class WheelBombRulesTests
    {
        #region Setup

        private RewardModel _reward;

        [SetUp]
        public void SetUp()
        {
            _reward = TestModels.Item("item");
        }

        #endregion

        #region Tests

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(3)]
        public void WheelModel_CountsEveryBombSlice(int bombCount)
        {
            Assert.AreEqual(bombCount, CreateWheel(bombCount).BombCount);
        }

        [Test]
        public void RiskyZoneType_WithExactlyOneBomb_IsAccepted()
        {
            var zoneType = TestModels.ZoneType(0, false, new WheelTierModel(1, CreateWheel(1)));

            Assert.AreEqual(1, zoneType.RequiredBombCount);
        }

        [Test]
        public void SafeZoneType_WithNoBomb_IsAccepted()
        {
            var zoneType = TestModels.ZoneType(5, true, new WheelTierModel(1, CreateWheel(0)));

            Assert.AreEqual(0, zoneType.RequiredBombCount);
        }

        [TestCase(0)]
        [TestCase(2)]
        public void RiskyZoneType_WithoutExactlyOneBomb_Throws(int bombCount)
        {
            var tier = new WheelTierModel(1, CreateWheel(bombCount));

            Assert.Throws<ArgumentException>(() => TestModels.ZoneType(0, false, tier));
        }

        [TestCase(1)]
        [TestCase(2)]
        public void SafeZoneType_WithABomb_Throws(int bombCount)
        {
            var tier = new WheelTierModel(1, CreateWheel(bombCount));

            Assert.Throws<ArgumentException>(() => TestModels.ZoneType(5, true, tier));
        }

        [Test]
        public void ZoneType_RejectsABadWheelInALaterTier()
        {
            var goodTier = new WheelTierModel(1, CreateWheel(1));
            var badTier = new WheelTierModel(10, CreateWheel(2));

            Assert.Throws<ArgumentException>(() => TestModels.ZoneType(0, false, goodTier, badTier));
        }

        #endregion

        #region Helpers

        private WheelModel CreateWheel(int bombCount)
        {
            var slices = new SliceModel[bombCount + 2];
            for (var index = 0; index < slices.Length; index++)
            {
                if (index < bombCount)
                {
                    slices[index] = new BombSliceModel();
                }
                else
                {
                    slices[index] = new RewardSliceModel(_reward, 1);
                }
            }

            return TestModels.Wheel(slices);
        }

        #endregion
    }
}
