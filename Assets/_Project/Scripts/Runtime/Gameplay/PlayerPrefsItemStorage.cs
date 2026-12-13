using System;
using UnityEngine;

namespace WheelOfFortune.Gameplay
{
    public sealed class PlayerPrefsItemStorage : IItemStorage
    {
        #region Fields

        private readonly string _keyPrefix;

        #endregion

        public PlayerPrefsItemStorage(string keyPrefix)
        {
            if (string.IsNullOrEmpty(keyPrefix))
            {
                throw new ArgumentException("Item storage key prefix is required.", nameof(keyPrefix));
            }

            _keyPrefix = keyPrefix;
        }

        #region Public Methods

        public int GetCount(ItemRewardModel item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            return PlayerPrefs.GetInt(GetKey(item), 0);
        }

        public void Add(ItemRewardModel item, int amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }

            PlayerPrefs.SetInt(GetKey(item), GetCount(item) + amount);
            PlayerPrefs.Save();
        }

        #endregion

        #region Private Methods

        private string GetKey(ItemRewardModel item)
        {
            return _keyPrefix + item.Id;
        }

        #endregion
    }
}
