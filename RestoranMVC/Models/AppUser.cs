using Microsoft.AspNetCore.Identity;

namespace RestoranMVC.Models
{
    public class AppUser:IdentityUser
    {

        public string FullName { get; set; }
    }
}
