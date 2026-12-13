using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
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

        [SerializeField] private AssetReferenceT<ZoneSettings> _zoneSettingsReference;
        [SerializeField] private AssetReferenceT<EconomySettings> _economySettingsReference;
        [SerializeField] private WheelGameViews _views;
        [SerializeField, Range(MIN_TARGET_FRAME_RATE, MAX_TARGET_FRAME_RATE)] private int _targetFrameRate = 60;

        private WheelGamePresenter _presenter;

        #endregion

        #region Unity Methods

        private void Awake()
        {
            Application.targetFrameRate = Mathf.Clamp(_targetFrameRate, MIN_TARGET_FRAME_RATE, MAX_TARGET_FRAME_RATE);
        }

        private IEnumerator Start()
        {
            var zoneSettingsHandle = _zoneSettingsReference.LoadAssetAsync();
            var economySettingsHandle = _economySettingsReference.LoadAssetAsync();
            yield return zoneSettingsHandle;
            yield return economySettingsHandle;

            if (zoneSettingsHandle.Status != AsyncOperationStatus.Succeeded || economySettingsHandle.Status != AsyncOperationStatus.Succeeded)
            {
                Debug.LogError($"{name}: game settings could not be loaded through Addressables.", this);
                yield break;
            }

            Compose(zoneSettingsHandle.Result, economySettingsHandle.Result);
            if (isActiveAndEnabled)
            {
                _presenter.Enable();
            }

            _presenter.StartGame();
        }

        private void OnEnable()
        {
            _presenter?.Enable();
        }

        private void OnDisable()
        {
            _presenter?.Disable();
        }

        private void OnDestroy()
        {
            ReleaseIfLoaded(_zoneSettingsReference);
            ReleaseIfLoaded(_economySettingsReference);
        }

        #endregion

        #region Private Methods

        private void Compose(ZoneSettings zoneSettings, EconomySettings economySettings)
        {
            var configuration = new GameConfiguration(zoneSettings, economySettings);
            EnsureWheelsFitView(configuration);

            var events = new EventBus();
            var wallet = new PlayerPrefsWallet(configuration.WalletKeyPrefix);
            var items = new PlayerPrefsItemStorage(configuration.ItemStorageKeyPrefix);
            var session = new GameSession(configuration.ZoneRules, configuration.EconomyRules, new SystemRandomProvider(), wallet, items, events);
            _presenter = new WheelGamePresenter(events, session, configuration, _views);
        }

        private static void ReleaseIfLoaded(AssetReference reference)
        {
            if (reference != null && reference.IsValid())
            {
                reference.ReleaseAsset();
            }
        }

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
            var zoneSettings = _zoneSettingsReference?.editorAsset;
            if (!zoneSettings || _views == null || !_views.WheelViewMono)
            {
                return;
            }

            foreach (var zoneType in zoneSettings.ZoneTypes)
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
