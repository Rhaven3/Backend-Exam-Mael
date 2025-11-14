using ApiEnCouches.DataAccess.Entity;
using ApiEnCouches.Service.DataTransferObject;

namespace ApiEnCouches.Service.IService;

public interface IRoomService
{
    Task<GetRoomDTO> GetById(int id);
    Task<List<GetRoomDTO>> GetAll();
    Task CreateRoom(CreateRoomDTO roomDto);
}