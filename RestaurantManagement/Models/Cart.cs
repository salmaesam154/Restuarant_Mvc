using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantManagement.Models
{
    public class Cart
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }   // هي دي اللي بتربط الكارت بالمستخدم

        [Required]
        public int MenuItemId { get; set; }  // المنتج اللي ضافه المستخدم

        public int Quantity { get; set; } = 1;

        public DateTime AddedAt { get; set; } = DateTime.Now;

        // العلاقات (Relationships)
        [ForeignKey("MenuItemId")]
        public MenuItem MenuItem { get; set; }

    }
}
