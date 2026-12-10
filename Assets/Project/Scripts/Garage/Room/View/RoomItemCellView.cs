using System;
using Project.Scripts.Garage.Room.RoomItems;
using RecyclableScrollRect;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Scripts.Garage.Room.View
{
    public sealed class RoomItemCellView : MonoBehaviour, IItem
    {
        [SerializeField] private TextMeshProUGUI _itemNameText;
        [SerializeField] private Button _itemButton;
        [SerializeField] private RoomItemData _itemData;

        public int ItemIndex { get; set; }
        public RSRBase RSRBase { get; set; }
        public RectTransform[] ItemsNeededForVisualUpdate { get; }
        public CanvasGroup CanvasGroup { get; }
        
        private Action<RoomItemData> _onItemSelected;

        private void OnEnable()
        {
            if (this._itemButton != null)
            {
                this._itemButton.onClick.AddListener(OnItemButtonClicked);
            }
        }

        private void OnDisable()
        {
            if (this._itemButton != null)
            {
                this._itemButton.onClick.RemoveListener(OnItemButtonClicked);
            }
        }

        private void OnItemButtonClicked()
        {
            if (this._itemData != null)
            {
                this._onItemSelected?.Invoke(this._itemData);
            }
        }

        public void Initialize(RoomItemData itemData, Action<RoomItemData> onItemSelected = null)
        {
            if (itemData == null)
            {
                Debug.LogError("ItemData is null.");
                return;
            }

            this._itemData = itemData;
            this._onItemSelected = onItemSelected;

            if (this._itemNameText != null)
            {
                this._itemNameText.text = itemData.itemName;
            }
        }
    }
}