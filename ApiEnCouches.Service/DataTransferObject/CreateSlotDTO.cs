namespace ApiEnCouches.Service.DataTransferObject;

public class CreateSlotDTO
{
    public int Id { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public int roomId { get; set; }
}