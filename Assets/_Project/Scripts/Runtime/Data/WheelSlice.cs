using System;
using UnityEngine;

namespace WheelOfFortune.Data
{
    [Serializable]
    public struct WheelSlice
    {
        [SerializeField] private SliceType _type;
        [SerializeField, Tooltip("Used by reward slices.")] private RewardDefinition _reward;
        [SerializeField, Min(1), Tooltip("Used by reward slices.")] private int _baseAmount;

        public SliceType Type
        {
            get { return _type; }
        }

        public RewardDefinition Reward
        {
            get { return _reward; }
        }

        public int BaseAmount
        {
            get { return _baseAmount; }
        }
    }
}
