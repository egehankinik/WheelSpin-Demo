using UnityEngine;

namespace WheelOfFortune.Data
{
    [CreateAssetMenu(fileName = "reward_", menuName = "WheelOfFortune/Reward Definition")]
    public sealed class RewardDefinition : ScriptableObject
    {
        #region Fields

        [SerializeField, Tooltip("Unique id, used as the save key for this reward.")]
        private string _id;
        [SerializeField] private Sprite _icon;
        [SerializeField, Tooltip("Currencies go to the wallet and can pay for revives. Items go to the item storage.")]
        private RewardType _type;
        [SerializeField, Min(0), Tooltip("Used by currencies.")] private int _startingBalance;

        #endregion

        #region Properties

        public string Id
        {
            get { return _id; }
        }

        public Sprite Icon
        {
            get { return _icon; }
        }

        public RewardType Type
        {
            get { return _type; }
        }

        public int StartingBalance
        {
            get { return _startingBalance; }
        }

        #endregion

        #region Editor

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!ConfigKeyRules.IsValidKey(_id))
            {
                Debug.LogError($"{name}: reward id '{_id}' must not be empty or contain spaces, it is used as a save key.", this);
            }

            if (_type != RewardType.Currency && _startingBalance > 0)
            {
                Debug.LogWarning($"{name}: starting balance is only used by currencies.", this);
            }

            if (!_icon)
            {
                Debug.LogError($"{name}: reward has no icon.", this);
            }
        }
#endif

        #endregion
    }
}
