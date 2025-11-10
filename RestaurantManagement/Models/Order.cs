using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Required]
        public string Status { get; set; } = "Pending";
        public int PreparationTime { get; set; } = 15;   
        public DateTime? EstimatedDeliveryTime { get; set; }

        [Required]
        public string OrderType { get; set; }

        // 🔸 عنوان التوصيل (إجباري لو Delivery)
        public string? DeliveryAddress { get; set; }

        public decimal TotalPrice { get; set; }

        // ربط المستخدم
        public string? CustomerId { get; set; }
        public string? CustomerEmail { get; set; }
        public string? CustomerPhone { get; set; }
        // ربط المستخدم بشكل كامل
        public AppUser? Customer { get; set; }




        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
