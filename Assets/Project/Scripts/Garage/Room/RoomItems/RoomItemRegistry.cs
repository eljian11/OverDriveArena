using System.Collections.Generic;
using UnityEngine;

namespace Project.Scripts.Garage.Room.RoomItems
{
    public class RoomItemRegistry : MonoBehaviour
    {
        [SerializeField]
        private List<RoomItemData> _roomItems = new();
        
        public List<RoomItemData> RoomItems => this._roomItems;
    }
}