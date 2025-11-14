using ApiEnCouches.DataAccess.Entity;

namespace ApiEnCouches.DataAccess.IDataAccess;

public interface ISlotDataAccess
{
    Task<List<Slot>> GetSlotsAsync();
    Task<Slot> GetSlotAsync(int id);
    Task CreateSlotAsync(Slot slot);
    Task DeleteSlotAsync(Slot slot);
}