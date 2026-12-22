using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace SklepInternetowy.Data;
// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    [Required(ErrorMessage = "Phone number is required.")]
    [Phone(ErrorMessage = "Invalid phone number.")]
    public override string? PhoneNumber { get; set; }
    public required string Name { get; set; }
    public required string Surename { get; set; }
}
