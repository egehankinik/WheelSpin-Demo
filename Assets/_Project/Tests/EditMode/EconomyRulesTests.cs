using System;
using NUnit.Framework;
using WheelOfFortune.Gameplay;

namespace WheelOfFortune.Tests
{
    public class EconomyRulesTests
    {
        #region Tests

        [TestCase(0, 25)]
        [TestCase(1, 50)]
        [TestCase(2, 100)]
        [TestCase(3, 200)]
        public void GetReviveCost_MultipliesWithEveryReviveUsed(int revivesUsed, int expectedCost)
        {
            var economy = new EconomyRules(TestModels.Currency("gold"), 25, 2f);

            Assert.AreEqual(expectedCost, economy.GetReviveCost(revivesUsed));
        }

        [Test]
        public void GetReviveCost_WithMultiplierOne_StaysFlat()
        {
            var economy = new EconomyRules(TestModels.Currency("gold"), 25, 1f);

            Assert.AreEqual(25, economy.GetReviveCost(5));
        }

        [Test]
        public void GetReviveCost_NeverOverflows()
        {
            var economy = new EconomyRules(TestModels.Currency("gold"), 25, 2f);

            Assert.AreEqual(int.MaxValue, economy.GetReviveCost(100));
        }

        [Test]
        public void Constructor_WithMultiplierBelowOne_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new EconomyRules(TestModels.Currency("gold"), 25, 0.5f));
        }

        #endregion
    }
}
