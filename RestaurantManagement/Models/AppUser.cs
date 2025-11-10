using Microsoft.AspNetCore.Identity;

namespace RestaurantManagement.Models
{
    public class AppUser:IdentityUser
    {
       public string? Address {  get; set; }
        public bool isblocked { get; set; }=false;


    }
}
