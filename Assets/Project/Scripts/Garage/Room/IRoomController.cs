using Project.Scripts.Environment.Garage.Room;
using Project.Scripts.Garage.Room.RoomItems;

namespace Project.Scripts.Garage.Room
{
    public interface IRoomController
    {
        void BeginPlacement(RoomItemData roomItemData);
    }
}