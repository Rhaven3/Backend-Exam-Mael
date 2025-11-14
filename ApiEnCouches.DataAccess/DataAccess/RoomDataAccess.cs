using ApiEnCouches.DataAccess.IDataAccess;
using ApiEnCouches.DataAccess.Entity;
using Microsoft.EntityFrameworkCore;

namespace ApiEnCouches.DataAccess.DataAccess;

public class RoomDataAccess : IRoomDataAccess
{
    private readonly AppDbContext _context;

    public RoomDataAccess(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Room>> GetRoomsAsync()
        => await _context.Rooms.ToListAsync();
    
    public async Task<Room> GetRoomAsync(int id)
        => await  _context.Rooms.FindAsync(id);

    public Task CreateRoomAsync(Room room)
    {
        _context.Rooms.Add(room);
        return _context.SaveChangesAsync();
    }
}