using System.ComponentModel.DataAnnotations;

namespace ApiEnCouches.DataAccess.Entity;

public class Slot
{
    [Required]
    public int Id { get; set; }
    [Required]
    public DateTime Start { get; set; }
    [Required] 
    public DateTime End { get; set; }
    
    [Required]
    public Room Room { get; set; }
    [Required]
    public User User { get; set; }
}