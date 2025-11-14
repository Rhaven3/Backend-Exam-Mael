using ApiEnCouches.DataAccess.IDataAccess;
using ApiEnCouches.DataAccess.Entity;
using ApiEnCouches.Service.DataTransferObject;
using ApiEnCouches.Service.IService;

namespace ApiEnCouches.Service.Service;

public class RoomServices : IRoomService
{
   private readonly IRoomDataAccess _roomDataAccess;

   public RoomServices(IRoomDataAccess roomDataAccess)
   {
      _roomDataAccess = roomDataAccess;
   }

   public async Task<GetRoomDTO> GetById(int id)
   {
      Room room = await _roomDataAccess.GetRoomAsync(id);
      if (room == null) return null;

      return new GetRoomDTO()
      {
         Id = room.Id,
         Name = room.Name,
         Capacity = room.Capacity
      };
   }

   public async Task<List<GetRoomDTO>> GetAll()
   {
      List<Room> rooms = await _roomDataAccess.GetRoomsAsync();
      if (rooms == null) return null;

      List<GetRoomDTO> roomsDTO = new List<GetRoomDTO>();
      foreach (Room room in rooms)
      {
         roomsDTO.Add(new GetRoomDTO()
         {
            Id = room.Id,
            Name = room.Name,
            Capacity = room.Capacity
         });
      }
      
      return roomsDTO;
   }

   public async Task CreateRoom(CreateRoomDTO roomDto)
   {
      CreateRoomDTO createRoomDto = roomDto;
      Room room = new Room()
      {
         Name = createRoomDto.Name,
         Capacity = createRoomDto.Capacity,
         Id = createRoomDto.Id,
         Slots = []
      };

      await _roomDataAccess.CreateRoomAsync(room);
   }
}