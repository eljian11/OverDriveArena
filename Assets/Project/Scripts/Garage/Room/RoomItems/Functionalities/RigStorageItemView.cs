using System.Collections.Generic;
using Project.Scripts.Garage.Room.Events;
using UnityEngine;
using VContainer;

namespace Project.Scripts.Garage.Room.RoomItems.Functionalities
{
    public sealed class RigStorageItemView : MonoBehaviour, IInteractableRoomItem
    {
        [SerializeField] private string _prompt = "Open Parts Storage";
        [SerializeField] private List<string> _allowedSlotFilters = new();

        private RoomInteractionBus _bus;

        public string InteractionPrompt => this._prompt;
        public Transform InteractionTransform => this.transform.childCount > 0 ? this.transform.GetChild(0) : this.transform;

        [Inject]
        public void Construct(RoomInteractionBus bus)
        {
            this._bus = bus;
        }

        public bool CanInteract() => true;

        public void Interact()
        {
            this._bus?.Publish(new StorageOpenedEvent(this._allowedSlotFilters));
        }
    }
}