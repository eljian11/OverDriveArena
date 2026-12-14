using System;
using R3;

namespace Project.Scripts.Garage.Room.Events
{
    public sealed class RoomInteractionBus : IDisposable
    {
        private readonly Subject<IRoomInteractionEvent> _events = new();
        public Observable<IRoomInteractionEvent> Events => this._events;

        public void Publish<T>(T interactionEvent) where T : IRoomInteractionEvent
        {
            this._events.OnNext(interactionEvent);
        }

        public void Dispose()
        {
            this._events.Dispose();
        }
    }
}