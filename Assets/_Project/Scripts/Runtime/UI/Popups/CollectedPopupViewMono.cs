using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WheelOfFortune.Core.Events;
using WheelOfFortune.UI.Common;
using WheelOfFortune.UI.Events;
using WheelOfFortune.UI.Rewards;

namespace WheelOfFortune.UI.Popups
{
    public sealed class CollectedPopupViewMono : PopupViewMono, ICollectedPopupView
    {
        #region Fields

        private const string CONTENT_NAME = "ui_popup_collected_content";
        private const string RESTART_BUTTON_NAME = "ui_button_collected_restart";
        private const string BALANCE_TEXT_NAME = "ui_text_collected_balance_value";
        private const string SUMMARY_CONTAINER_NAME = "ui_collected_summary_content";

        private static readonly Vector2 TOP_CENTER = new Vector2(0.5f, 1f);

        [SerializeField] private Button _restartButton;
        [SerializeField] private TMP_Text _balanceText;
        [SerializeField] private RectTransform _summaryContainer;
        [SerializeField] private RewardRowViewMono _rowPrefab;
        [SerializeField, Min(1)] private int _summaryColumns = 3;
        [SerializeField] private Vector2 _summarySpacing = new Vector2(20f, 10f);
        [SerializeField, Min(0f)] private float _contentHeightWithoutSummary = 400f;

        private readonly List<RewardRowViewMono> _rows = new List<RewardRowViewMono>();
        private IEventBus _events;

        #endregion

        #region Properties

        protected override string ContentName
        {
            get { return CONTENT_NAME; }
        }

        #endregion

        #region Unity Methods

        private void OnEnable()
        {
            _restartButton.onClick.AddListener(HandleRestartClicked);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            _restartButton.onClick.RemoveListener(HandleRestartClicked);
        }

        #endregion

        #region Public Methods

        public void Initialize(IEventBus events)
        {
            _events = events;
        }

        public void Show(IReadOnlyList<RewardDisplay> rewards, int balance)
        {
            _balanceText.text = AmountFormatter.Format(balance);
            ShowSummary(rewards);
            Open();
        }

        #endregion

        #region Private Methods

        private void ShowSummary(IReadOnlyList<RewardDisplay> rewards)
        {
            var rowSize = ((RectTransform)_rowPrefab.transform).rect.size;
            for (var rewardIndex = 0; rewardIndex < rewards.Count; rewardIndex++)
            {
                var row = GetRow(rewardIndex);
                row.Bind(rewards[rewardIndex].Icon, rewards[rewardIndex].Amount);
                PlaceRow(row, rewardIndex, rowSize);
                row.gameObject.SetActive(true);
            }

            for (var rowIndex = rewards.Count; rowIndex < _rows.Count; rowIndex++)
            {
                _rows[rowIndex].gameObject.SetActive(false);
            }

            var lineCount = (rewards.Count + _summaryColumns - 1) / _summaryColumns;
            var summaryHeight = Mathf.Max(0f, lineCount * (rowSize.y + _summarySpacing.y) - _summarySpacing.y);
            _summaryContainer.sizeDelta = new Vector2(_summaryContainer.sizeDelta.x, summaryHeight);
            Content.sizeDelta = new Vector2(Content.sizeDelta.x, _contentHeightWithoutSummary + summaryHeight);
        }

        private RewardRowViewMono GetRow(int index)
        {
            while (_rows.Count <= index)
            {
                var row = Instantiate(_rowPrefab, _summaryContainer);
                row.name = _rowPrefab.name;
                var rect = (RectTransform)row.transform;
                rect.anchorMin = TOP_CENTER;
                rect.anchorMax = TOP_CENTER;
                rect.pivot = TOP_CENTER;
                _rows.Add(row);
            }

            return _rows[index];
        }

        private void PlaceRow(RewardRowViewMono row, int index, Vector2 rowSize)
        {
            var column = index % _summaryColumns;
            var line = index / _summaryColumns;
            var lineWidth = _summaryColumns * rowSize.x + (_summaryColumns - 1) * _summarySpacing.x;
            var x = -lineWidth * 0.5f + rowSize.x * 0.5f + column * (rowSize.x + _summarySpacing.x);
            var y = -line * (rowSize.y + _summarySpacing.y);
            ((RectTransform)row.transform).anchoredPosition = new Vector2(x, y);
        }

        private void HandleRestartClicked()
        {
            _events.Publish(new RestartRequestedEvent());
        }

        #endregion

        #region Editor

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            _restartButton = UiReferenceFinder.Find<Button>(this, RESTART_BUTTON_NAME);
            _balanceText = UiReferenceFinder.Find<TMP_Text>(this, BALANCE_TEXT_NAME);
            _summaryContainer = UiReferenceFinder.Find<RectTransform>(this, SUMMARY_CONTAINER_NAME);
        }
#endif

        #endregion
    }
}
