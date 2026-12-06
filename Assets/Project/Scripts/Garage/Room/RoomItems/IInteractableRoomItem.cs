namespace Project.Scripts.Garage.Room.RoomItems
{
    public interface IInteractableRoomItem
    {
        string InteractionPrompt { get; }
        bool CanInteract();
        void Interact();
    }
}
