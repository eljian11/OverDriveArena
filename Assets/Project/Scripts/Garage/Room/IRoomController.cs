using Project.Scripts.Garage.Room.RoomItems;

namespace Project.Scripts.Garage.Room
{
    public interface IRoomController
    {
        bool IsPlacing { get; }
        void BeginPlacement(RoomItemData roomItemData);
    }
}