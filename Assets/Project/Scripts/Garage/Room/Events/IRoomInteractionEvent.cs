namespace Project.Scripts.Garage.Room.Events
{
    public interface IRoomInteractionEvent { }

    public readonly struct RepairRequestedEvent : IRoomInteractionEvent
    {
        public readonly float RepairAmount;
        public RepairRequestedEvent(float repairAmount) => this.RepairAmount = repairAmount;
    }
}