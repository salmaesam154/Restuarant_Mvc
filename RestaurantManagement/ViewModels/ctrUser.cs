using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.ViewModels
{
    public class ctrUser
    {
        [Required]
        public string UserName { get; set; } = null!;
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;
        [Required]
        [DataType(DataType.Password)]
         [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPasswrd { get; set; } = null!;
        public string Adress { get; set; }
    }
}
