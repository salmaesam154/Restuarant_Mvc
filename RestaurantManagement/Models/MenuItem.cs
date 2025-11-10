using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantManagement.Models
{
    public class MenuItem:BaseEntity
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; }
        [StringLength(100)]

        public string? Description { get; set; }
        [Required(ErrorMessage ="The price is required")]
        [Range(1, double.MaxValue, ErrorMessage = "Price must be positive")]
        public decimal Price { get; set; }
        //[ForeignKey("catogry")]
        public int CatogryId { get; set; }
        public int Quantity { get; set; } = 0;

        public Catogry? Catogry { get; set; }
        public bool IsAvailable { get; set; } = true;
        [Display(Name = "Image")]

        public string? ImagePath { get; set; } = "no image";
        public List<OrderItem> OrderItems { get; set; }
        public int PreparationTime { get; set; } = 15; 





    }
}
