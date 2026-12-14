using Project.Scripts.Garage.Room.Events;
using UnityEngine;
using VContainer;

namespace Project.Scripts.Garage.Room.RoomItems.Functionalities
{
    public sealed class RepairStationItemView : MonoBehaviour, IInteractableRoomItem
    {
        [SerializeField] private string _prompt = "Repair Active Vehicle";
        [SerializeField] private float _repairAmount = 50f;
        [SerializeField] private bool _isPassiveAutoRepair = false;
        [SerializeField] private float _passiveRepairPerSecond = 5f;

        private RoomInteractionBus _bus;

        public Transform InteractionTransform => this.transform.childCount > 0 ? this.transform.GetChild(0) : this.transform;
        public string InteractionPrompt => this._prompt;

        [Inject]
        public void Construct(RoomInteractionBus bus)
        {
            this._bus = bus;
        }

        private void Update()
        {
            if (this._isPassiveAutoRepair && this._bus != null)
            {
                this._bus.Publish(new RepairRequestedEvent(this._passiveRepairPerSecond * Time.deltaTime));
            }
        }

        public bool CanInteract() => !this._isPassiveAutoRepair;

        public void Interact()
        {
            this._bus?.Publish(new RepairRequestedEvent(this._repairAmount));
        }
    }
}