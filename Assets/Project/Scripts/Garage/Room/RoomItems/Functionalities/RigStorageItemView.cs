using System;
using System.Collections.Generic;
using UnityEngine;

namespace Project.Scripts.Garage.Room.RoomItems.Functionalities
{
    public sealed class RigStorageItemView : MonoBehaviour, IInteractableRoomItem
    {
        [SerializeField] private string _prompt = "Open Parts Storage";
        
        [SerializeField] private List<string> _allowedSlotFilters = new();

        public static event Action<IReadOnlyList<string>> OnStorageOpened;

        public string InteractionPrompt => this._prompt;
        public Transform InteractionTransform => this.transform.GetChild(0);

        public bool CanInteract() => true;

        public void Interact()
        {
            OnStorageOpened?.Invoke(this._allowedSlotFilters);
        }
    }
}
