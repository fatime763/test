using Microsoft.AspNetCore.Identity;

namespace VegetablesMVC.Models
{
    public class AppUser:IdentityUser
    {
        public string FullName {  get; set; }
        public bool isActivated {  get; set; }
    }
}
