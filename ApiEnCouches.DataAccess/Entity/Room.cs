using System.ComponentModel.DataAnnotations;

namespace ApiEnCouches.DataAccess.Entity;

public class Room
{
    [Required]
    public int Id { get; set; }
    [Required, StringLength(50)]
    public string Name { get; set; }
    public int Capacity { get; set; }
    
    public List<Slot> Slots { get; set; }
}