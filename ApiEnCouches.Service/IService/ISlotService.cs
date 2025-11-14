using ApiEnCouches.Service.DataTransferObject;

namespace ApiEnCouches.Service.IService;

public interface ISlotService
{
    Task<GetSlotDTO> GetById(int id);
    Task<List<GetSlotDTO>> GetAll();
    Task CreateSlot(CreateSlotDTO slotDto);
    Task DeleteSlot(int id);
    
}