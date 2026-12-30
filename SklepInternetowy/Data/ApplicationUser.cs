using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace SklepInternetowy.Data;
// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    [Required(ErrorMessage = "Numer telefonu jest wymagany")]
    [Phone(ErrorMessage = "Zły numer telefonu")]
    public override string? PhoneNumber { get; set; }
    public required string Name { get; set; }
    public required string Surename { get; set; }
}
