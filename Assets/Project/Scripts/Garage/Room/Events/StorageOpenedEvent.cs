using System.Collections.Generic;

namespace Project.Scripts.Garage.Room.Events
{
    public readonly struct StorageOpenedEvent : IRoomInteractionEvent
    {
        public readonly IReadOnlyList<string> AllowedSlotFilters;
        public StorageOpenedEvent(IReadOnlyList<string> allowedSlotFilters) 
            => this.AllowedSlotFilters = allowedSlotFilters;
    }
}