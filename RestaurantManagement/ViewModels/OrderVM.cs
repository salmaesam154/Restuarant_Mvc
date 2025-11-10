using RestaurantManagement.Models;
using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.ViewModels
{
    public class OrderVM
    {
        [Required]
        public string CustomerName { get; set; } = null!;

        [Required]
        [EmailAddress]
        public string CustomerEmail { get; set; } = null!;

        [Required]
        public string CustomerPhone { get; set; } = null!;

        public List<OrderItem> OrderItems { get; set; } = new();

        public decimal TotalPrice { get; set; }
    }
}
