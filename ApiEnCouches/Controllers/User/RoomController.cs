using ApiEnCouches.Service.DataTransferObject;
using ApiEnCouches.Service.IService;
using Microsoft.AspNetCore.Mvc;

namespace ApiEnCouches.Controllers.User;

[ApiController]
[Route("[controller]")]
public class RoomController : Controller
{
    private readonly IRoomService _roomService;
    public  RoomController(IRoomService roomService)
    {
        _roomService = roomService;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        GetRoomDTO roomDTO = await _roomService.GetById(id);
        if (roomDTO == null) return NotFound();
        return Ok(roomDTO);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        List<GetRoomDTO> roomsDTO = await _roomService.GetAll();
        if (roomsDTO == null) return NotFound();
        return Ok(roomsDTO);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRoomDTO createRoomDto)
    {
        await _roomService.CreateRoom(createRoomDto);
        return Ok(createRoomDto);
    }
}