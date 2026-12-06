using System.Collections.Generic;
using UnityEngine;

namespace Project.Scripts.Environment.Garage.Room.Item
{
    public class RoomItemRegistry : MonoBehaviour
    {
        [SerializeField]
        private List<RoomItemData> _roomItems = new();
        
        public List<RoomItemData> RoomItems => this._roomItems;
    }
}