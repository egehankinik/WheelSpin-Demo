using UnityEngine;

namespace WheelOfFortune.Data
{
    [CreateAssetMenu(fileName = "economy_settings", menuName = "WheelOfFortune/Economy Settings")]
    public sealed class EconomySettings : ScriptableObject
    {
        #region Fields

        [SerializeField] private RewardDefinition _reviveCurrency;
        [SerializeField, Min(0), Tooltip("Cost of the first revive in a run.")] private int _baseReviveCost = 25;
        [SerializeField, Min(1f), Tooltip("Each revive in the same run costs this many times the previous one. Resets when a new run starts.")]
        private float _reviveCostMultiplier = 2f;
        [SerializeField] private string _walletKeyPrefix = "wallet_";
        [SerializeField] private string _itemStorageKeyPrefix = "items_";

        #endregion

        #region Properties

        public RewardDefinition ReviveCurrency
        {
            get { return _reviveCurrency; }
        }

        public int BaseReviveCost
        {
            get { return _baseReviveCost; }
        }

        public float ReviveCostMultiplier
        {
            get { return _reviveCostMultiplier; }
        }

        public string WalletKeyPrefix
        {
            get { return _walletKeyPrefix; }
        }

        public string ItemStorageKeyPrefix
        {
            get { return _itemStorageKeyPrefix; }
        }

        #endregion

        #region Editor

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!_reviveCurrency)
            {
                Debug.LogError($"{name}: revive currency is not assigned.", this);
            }
            else if (_reviveCurrency.Type != RewardType.Currency)
            {
                Debug.LogError($"{name}: {_reviveCurrency.name} is not marked as a currency.", this);
            }

            if (!ConfigKeyRules.IsValidKey(_walletKeyPrefix))
            {
                Debug.LogError($"{name}: wallet key prefix '{_walletKeyPrefix}' must not be empty or contain spaces.", this);
            }

            if (!ConfigKeyRules.IsValidKey(_itemStorageKeyPrefix))
            {
                Debug.LogError($"{name}: item storage key prefix '{_itemStorageKeyPrefix}' must not be empty or contain spaces.", this);
            }

            if (_walletKeyPrefix == _itemStorageKeyPrefix)
            {
                Debug.LogError($"{name}: wallet and item storage key prefixes must be different, or saved values can overwrite each other.", this);
            }
        }
#endif

        #endregion
    }
}
