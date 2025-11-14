using ApiEnCouches.DataAccess.Entity;

namespace ApiEnCouches.Service.DataTransferObject;

public class GetSlotDTO
{
    public int Id { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public Room room { get; set; }
}