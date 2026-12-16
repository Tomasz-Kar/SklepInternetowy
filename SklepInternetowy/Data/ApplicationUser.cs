using Microsoft.AspNetCore.Identity;
namespace SklepInternetowy.Data;
// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    public required string Name { get; set; }
    public required string Surename { get; set; }
}
