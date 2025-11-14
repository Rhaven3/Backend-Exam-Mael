using ApiEnCouches.DataAccess.Entity;
namespace ApiEnCouches.DataAccess.IDataAccess;

public interface IRoomDataAccess
{
    Task<List<Room>> GetRoomsAsync();
    Task<Room> GetRoomAsync(int id);
    Task CreateRoomAsync(Room room);
}