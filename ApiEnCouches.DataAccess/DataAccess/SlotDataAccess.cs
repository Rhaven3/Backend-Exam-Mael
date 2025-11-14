using ApiEnCouches.DataAccess.Entity;
using ApiEnCouches.DataAccess.IDataAccess;
using Microsoft.EntityFrameworkCore;

namespace ApiEnCouches.DataAccess.DataAccess;

public class SlotDataAccess : ISlotDataAccess
{
    private readonly AppDbContext _context;

    public SlotDataAccess(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Slot>> GetSlotsAsync()
        => await _context.Slots.ToListAsync();

    public async Task<Slot> GetSlotAsync(int id)
    => await _context.Slots.FindAsync(id);
    

    public Task CreateSlotAsync(Slot slot)
    {
        _context.Slots.Add(slot);
        return _context.SaveChangesAsync();
    }

    public Task DeleteSlotAsync(Slot slot)
    {
        _context.Slots.Remove(slot);
        return _context.SaveChangesAsync();
    }
}