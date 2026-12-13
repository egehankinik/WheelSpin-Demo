using NUnit.Framework;
using UnityEngine;
using WheelOfFortune.Gameplay;

namespace WheelOfFortune.Tests
{
    public class PlayerPrefsItemStorageTests
    {
        #region Setup

        private const string KEY_PREFIX = "wheel_of_fortune_item_tests_";

        private ItemRewardModel _sword;
        private ItemRewardModel _shield;
        private PlayerPrefsItemStorage _storage;

        [SetUp]
        public void SetUp()
        {
            _sword = TestModels.Item("sword");
            _shield = TestModels.Item("shield");
            DeleteKeys();
            _storage = new PlayerPrefsItemStorage(KEY_PREFIX);
        }

        [TearDown]
        public void TearDown()
        {
            DeleteKeys();
        }

        #endregion

        #region Tests

        [Test]
        public void NewItem_StartsAtZero()
        {
            Assert.AreEqual(0, _storage.GetCount(_sword));
        }

        [Test]
        public void Add_AccumulatesPerItem()
        {
            _storage.Add(_sword, 2);
            _storage.Add(_sword, 3);
            _storage.Add(_shield, 1);

            Assert.AreEqual(5, _storage.GetCount(_sword));
            Assert.AreEqual(1, _storage.GetCount(_shield));
        }

        [Test]
        public void Count_PersistsAcrossStorageInstances()
        {
            _storage.Add(_sword, 4);

            Assert.AreEqual(4, new PlayerPrefsItemStorage(KEY_PREFIX).GetCount(_sword));
        }

        #endregion

        #region Helpers

        private void DeleteKeys()
        {
            PlayerPrefs.DeleteKey(KEY_PREFIX + _sword.Id);
            PlayerPrefs.DeleteKey(KEY_PREFIX + _shield.Id);
        }

        #endregion
    }
}
