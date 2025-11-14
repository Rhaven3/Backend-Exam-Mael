using System.ComponentModel.DataAnnotations;

namespace ApiEnCouches.DataAccess.Entity;

public class User
{
    [Required]
    public int Id { get; set; }
    [Required]
    [EmailAddress]
    public string Email { get; set; }
    [Required]
    public string Password { get; set; }
    [Required]
    public string FirstName { get; set; }
    [Required]
    public string LastName { get; set; }
    
    public List<Slot> Slots { get; set; }
}