using System.Collections.Generic;
using Project.Scripts.Garage.Room.RoomItems;
using RecyclableScrollRect;
using UnityEngine;

namespace Project.Scripts.Garage.Room.View
{
    public sealed class RoomItemScrollerController : RSRDataSource
    {
        [Header("RSR References")]
        [SerializeField] private RSR _scrollRect;
        [SerializeField] private GameObject[] _prototypeItems;
        [SerializeField] private float _itemWidth = 160f;
        [SerializeField] private RoomItemRegistry _roomItemRegistry;
        private RoomController _roomController;

        private readonly List<RoomItemData> _roomItems = new();
        private readonly Dictionary<string, int> _ownedCounts = new();
        private bool _isInitialized;

        public override GameObject[] PrototypeItems => this._prototypeItems;

        private void Start()
        {
            this._roomController = RoomController.Instance;
            Bind(this._roomItemRegistry.RoomItems);
        }

        private void Bind(IReadOnlyList<RoomItemData> items, IReadOnlyDictionary<string, int> ownedCounts = null)
        {
            this._roomItems.Clear();
            
            foreach (RoomItemData t in items)
            {
                if (t != null)
                {
                    this._roomItems.Add(t);
                }
            }

            this._ownedCounts.Clear();
            if (ownedCounts != null)
            {
                foreach (var kvp in ownedCounts)
                {
                    this._ownedCounts[kvp.Key] = kvp.Value;
                }
            }

            if (!this._isInitialized)
            {
                this._scrollRect.Initialize(this);
                this._isInitialized = true;
            }
            else
            {
                this._scrollRect.ReloadData();
            }
        }

        public void RefreshCounts(IReadOnlyDictionary<string, int> ownedCounts)
        {
            this._ownedCounts.Clear();
            
            foreach (var kvp in ownedCounts)
            {
                this._ownedCounts[kvp.Key] = kvp.Value;
            }

            if (this._isInitialized)
            {
                this._scrollRect.ReloadData();
            }
        }

        public override int GetItemsCount(int sectionIndex) => this._roomItems.Count;

        public override float GetItemSize(ItemData itemData) => this._itemWidth;

        public override GameObject GetItemPrototype(ItemData itemData) => this._prototypeItems[0];

        public override void SetItemData(IItem item, ItemData itemData)
        {
            if (item is not RoomItemCellView cellView)
            {
                return;
            }

            var data = this._roomItems[itemData.itemIndex];
            
            int count = this._ownedCounts.TryGetValue(data.itemId, out int storedCount)
                ? storedCount
                : 1;

            cellView.Initialize(data, HandleRoomItemSelected);
        }

        private void HandleRoomItemSelected(RoomItemData selectedItem)
        {
            if (this._roomController != null)
            {
                this._roomController.BeginPlacement(selectedItem);
            }
        }
    }
}