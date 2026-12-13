using System;
using UnityEngine;
using WheelOfFortune.Configuration;
using WheelOfFortune.Core.Events;
using WheelOfFortune.Data;
using WheelOfFortune.Gameplay;

namespace WheelOfFortune.Presentation
{
    public sealed class WheelGameBootstrapMono : MonoBehaviour
    {
        #region Fields

        private const int MIN_TARGET_FRAME_RATE = 30;
        private const int MAX_TARGET_FRAME_RATE = 120;

        [SerializeField] private ZoneSettings _zoneSettings;
        [SerializeField] private EconomySettings _economySettings;
        [SerializeField] private WheelGameViews _views;
        [SerializeField, Range(MIN_TARGET_FRAME_RATE, MAX_TARGET_FRAME_RATE)] private int _targetFrameRate = 60;

        private WheelGamePresenter _presenter;

        #endregion

        #region Unity Methods

        private void Awake()
        {
            Application.targetFrameRate = Mathf.Clamp(_targetFrameRate, MIN_TARGET_FRAME_RATE, MAX_TARGET_FRAME_RATE);

            var configuration = new GameConfiguration(_zoneSettings, _economySettings);
            EnsureWheelsFitView(configuration);

            var events = new EventBus();
            var wallet = new PlayerPrefsWallet(configuration.WalletKeyPrefix);
            var items = new PlayerPrefsItemStorage(configuration.ItemStorageKeyPrefix);
            var session = new GameSession(configuration.ZoneRules, configuration.EconomyRules, new SystemRandomProvider(), wallet, items, events);
            _presenter = new WheelGamePresenter(events, session, configuration, _views);
        }

        private void OnEnable()
        {
            _presenter?.Enable();
        }

        private void Start()
        {
            _presenter?.StartGame();
        }

        private void OnDisable()
        {
            _presenter?.Disable();
        }

        #endregion

        #region Private Methods

        private void EnsureWheelsFitView(GameConfiguration configuration)
        {
            foreach (var wheel in configuration.WheelDefinitions)
            {
                if (!_views.WheelView.CanDisplay(wheel))
                {
                    throw new InvalidOperationException($"{wheel.name} has {wheel.SliceCount} slices but the wheel view can show 1 to {_views.WheelView.SliceCapacity}.");
                }
            }
        }

        #endregion

        #region Editor

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!_zoneSettings || _views == null || !_views.WheelViewMono)
            {
                return;
            }

            foreach (var zoneType in _zoneSettings.ZoneTypes)
            {
                if (!zoneType)
                {
                    continue;
                }

                foreach (var tier in zoneType.WheelTiers)
                {
                    if (tier.Wheel && !_views.WheelView.CanDisplay(tier.Wheel))
                    {
                        Debug.LogError($"{tier.Wheel.name} has {tier.Wheel.SliceCount} slices but the wheel view can show 1 to {_views.WheelView.SliceCapacity}.", this);
                    }
                }
            }
        }
#endif

        #endregion
    }
}
