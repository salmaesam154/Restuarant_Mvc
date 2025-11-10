using Microsoft.AspNetCore.Mvc.Rendering;
using RestaurantManagement.Validation;
using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.ViewModels
{

    public class ItemsVM
    {
        public int id { get; set; }
        [Required(ErrorMessage = "Item name is required")]
        [StringLength(30, ErrorMessage = "Name cannot exceed 30 characters")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Price is required")]
        [Range(1, double.MaxValue, ErrorMessage = "Price must be positive")]

        [DataType(DataType.Currency)]
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; } = true;
        public string? CategoryName { get; set; }

        public int PreparationTime { get; set; }


        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }


        [MaxSizeImageValidationcs(10485760)]
        public IFormFile? ImageFile { get; set; }

        [Required(ErrorMessage = "Category is requried")]
        [Display(Name = "Category")]
        public int CatogryId { get; set; }
        public SelectList? Categories { get; set; }
    }
    public class CategoryVM
    {
        public int Id { get; set; }
        public string Name { get; set; }

    }
}
