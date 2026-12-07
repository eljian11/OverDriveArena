using System;
using UnityEngine;

namespace Project.Scripts.Garage.Room.RoomItems.Functionalities
{
    public sealed class RepairStationItemView : MonoBehaviour, IInteractableRoomItem
    {
        [SerializeField] private string _prompt = "Repair Active Vehicle";
        [SerializeField] private float _repairAmount = 50f;
        [SerializeField] private bool _isPassiveAutoRepair = false;
        [SerializeField] private float _passiveRepairPerSecond = 5f;

        public static event Action<float> OnRepairRequested;

        public Transform InteractionTransform => this.transform.GetChild(0);
        public string InteractionPrompt => this._prompt;

        private void Update()
        {
            if (this._isPassiveAutoRepair)
            {
                OnRepairRequested?.Invoke(this._passiveRepairPerSecond * Time.deltaTime);
            }
        }

        public bool CanInteract()
        {
            return this._isPassiveAutoRepair == false;
        }

        public void Interact()
        {
            OnRepairRequested?.Invoke(this._repairAmount);
        }
    }
}
