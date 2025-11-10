using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.Models
{
    public class Catogry:BaseEntity
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; }
        [StringLength(50)]

        public string? Description { get; set; }
        public List<MenuItem>? MenuItems { get; set; }

    }
}
