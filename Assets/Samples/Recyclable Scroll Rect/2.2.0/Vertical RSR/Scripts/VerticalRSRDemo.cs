// Copyright (c) 2026 Maged Farid
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
using System.Collections.Generic;
using UnityEngine;

namespace RecyclableScrollRect
{
    public class VerticalRSRDemo : RSRDataSource
    {
        [SerializeField] private int _itemsCount;
        [SerializeField] private RSR _scrollRect;
        [SerializeField] private GameObject[] _prototypeItems;
        [SerializeField] private int _itemsToReloadTo;
        
        private List<string> _dataSource;

        public override GameObject[] PrototypeItems => _prototypeItems;

        private void Start()
        {
            _dataSource = new List<string>();
            for (var i = 0; i < _itemsCount; i++)
                _dataSource.Add(i.ToString());
            _scrollRect.Initialize(this);
        }

        [ContextMenu(nameof(ReloadData))]
        public void ReloadData()
        {
            if (_itemsToReloadTo < _itemsCount)
            {
                _dataSource.RemoveRange(_itemsToReloadTo, _itemsCount - _itemsToReloadTo);
            }
            else
            {
                for (int i = _itemsCount; i < _itemsToReloadTo; i++)
                {
                    _dataSource.Add(i.ToString());
                }
            }

            _itemsCount = _itemsToReloadTo;
            _scrollRect.ReloadData(true);
        }
        
        public override int GetItemsCount(int sectionIndex)
        {
            return _itemsCount;
        }

        public override float GetItemSize(ItemData itemData)
        {
            return 40.22f;
        }

        public override void SetItemData(IItem item, ItemData itemData)
        {
            (item as DemoItemPrototype)?.Initialize(_dataSource[itemData.itemIndex]);
        }

        public override GameObject GetItemPrototype(ItemData itemData)
        {
            if (itemData.itemIndex % 2 == 0)
                return _prototypeItems[0];
            return _prototypeItems[1];
        }
    }
}