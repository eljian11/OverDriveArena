using UnityEngine;

namespace Project.Scripts.Garage.Room.RoomItems
{
    public sealed class RoomItemView : MonoBehaviour
    {
        public RoomItemData Data { get; private set; }
        public Vector2Int OriginCell { get; private set; }
        public int RotationStep { get; private set; }

        private IInteractableRoomItem _interactable;

        private void Awake()
        {
            this._interactable = GetComponent<IInteractableRoomItem>();
        }

        public void Initialize(RoomItemData data, Vector2Int originCell, int rotationStep)
        {
            this.Data = data;
            this.OriginCell = originCell;
            this.RotationStep = rotationStep;
        }

        public bool TryInteract()
        {
            if (this._interactable == null || this._interactable.CanInteract() == false)
            {
                return false;                
            }

            this._interactable.Interact();
            
            return true;
        }
    }
}
