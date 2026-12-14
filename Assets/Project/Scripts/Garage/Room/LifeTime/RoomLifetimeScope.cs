using Project.Scripts.Garage.Room.Events;
using Project.Scripts.Garage.Room.RoomItems;
using Project.Scripts.Garage.Room.View;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Project.Scripts.Garage.Room.LifeTime
{
    public sealed class RoomLifetimeScope : LifetimeScope
    {
        [SerializeField] private RoomController _roomController;
        [SerializeField] private RoomItemPlacementHandler _placementHandler;
        [SerializeField] private RoomItemRegistry _itemRegistry;
        [SerializeField] private RoomItemScrollerController _scrollerController;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<RoomInteractionBus>(Lifetime.Singleton);

            builder.RegisterComponent(this._roomController).As<IRoomController>();
            builder.RegisterComponent(this._placementHandler);
            builder.RegisterComponent(this._itemRegistry);
            builder.RegisterComponent(this._scrollerController);
        }
    }
}