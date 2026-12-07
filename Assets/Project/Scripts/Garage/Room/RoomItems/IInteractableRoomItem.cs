using UnityEngine;

namespace Project.Scripts.Garage.Room.RoomItems
{
    public interface IInteractableRoomItem
    {
        Transform InteractionTransform { get; }
        string InteractionPrompt { get; }
        bool CanInteract();
        void Interact();
    }
}
