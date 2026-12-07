using UnityEngine;
using UnityEngine.Events;

namespace Project.Scripts.Garage.Room.RoomItems.Functionalities
{
    public sealed class InteractivePropItemView : MonoBehaviour, IInteractableRoomItem
    {
        [SerializeField] private string _prompt = "Use";
        [SerializeField] private Transform _useAnchorPoint;
        [SerializeField] private bool _isToggleable = true;
        [SerializeField] private UnityEvent<bool> _onStateChanged;
        [SerializeField] private UnityEvent _onUsed;

        private bool _isActive;
        private bool _isOccupiedByPerson;

        public Transform UseAnchorPoint => this._useAnchorPoint != null ? this._useAnchorPoint : this.transform;
        public bool IsAvailableForPerson => !this._isOccupiedByPerson;
        public Transform InteractionTransform => this.transform.GetChild(0);
        public string InteractionPrompt => this._prompt;

        public bool CanInteract()
        {
            return this._isOccupiedByPerson == false;
        }

        public void Interact()
        {
            if (this._isToggleable)
            {
                this._isActive = !this._isActive;
                this._onStateChanged?.Invoke(this._isActive);
            }

            this._onUsed?.Invoke();
        }

        // Called by your NPC/Crew AI when a person walks up to use the TV or vending machine
        public bool TryReserve(out Transform anchor)
        {
            if (this._isOccupiedByPerson)
            {
                anchor = null;
                return false;
            }

            this._isOccupiedByPerson = true;
            anchor = this.UseAnchorPoint;
            Interact();
            return true;
        }

        public void Release()
        {
            this._isOccupiedByPerson = false;
        }
    }
}