using System.Collections.Generic;
using UnityEngine;

namespace WheelOfFortune.Data
{
    [CreateAssetMenu(fileName = "wheel_", menuName = "WheelOfFortune/Wheel Definition")]
    public sealed class WheelDefinition : ScriptableObject
    {
        #region Fields

        private const int MAX_BOMB_COUNT = 1;

        [SerializeField] private string _title;
        [SerializeField] private string _subtitle;
        [SerializeField] private Sprite _wheelSprite;
        [SerializeField] private Sprite _indicatorSprite;
        [SerializeField] private Color _glowColor = new Color(1f, 1f, 1f, 0.25f);
        [SerializeField] private List<WheelSlice> _slices = new List<WheelSlice>();

        #endregion

        #region Properties

        public string Title
        {
            get { return _title; }
        }

        public string Subtitle
        {
            get { return _subtitle; }
        }

        public Sprite WheelSprite
        {
            get { return _wheelSprite; }
        }

        public Sprite IndicatorSprite
        {
            get { return _indicatorSprite; }
        }

        public Color GlowColor
        {
            get { return _glowColor; }
        }

        public IReadOnlyList<WheelSlice> Slices
        {
            get { return _slices; }
        }

        public int SliceCount
        {
            get { return _slices.Count; }
        }

        public float SliceAngle
        {
            get
            {
                if (SliceCount == 0)
                {
                    return 0f;
                }

                return 360f / SliceCount;
            }
        }

        public int BombCount
        {
            get
            {
                var count = 0;
                foreach (var slice in _slices)
                {
                    if (slice.Type == SliceType.Bomb)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        #endregion

        #region Editor

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (_slices.Count == 0)
            {
                Debug.LogError($"{name}: wheel has no slices.", this);
            }

            if (string.IsNullOrWhiteSpace(_title))
            {
                Debug.LogError($"{name}: wheel title is empty.", this);
            }

            for (var sliceIndex = 0; sliceIndex < _slices.Count; sliceIndex++)
            {
                var slice = _slices[sliceIndex];
                if (slice.Type == SliceType.Reward && !slice.Reward)
                {
                    Debug.LogError($"{name}: slice {sliceIndex} has no reward assigned.", this);
                }
            }

            if (BombCount > MAX_BOMB_COUNT)
            {
                Debug.LogError($"{name}: wheel has {BombCount} bombs, a wheel can have at most {MAX_BOMB_COUNT}.", this);
            }
        }
#endif

        #endregion
    }
}
