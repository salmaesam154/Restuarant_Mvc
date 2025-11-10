namespace RestaurantManagement.Models
{
    public class DailyItemStats
    {
        public int Id { get; set; }
        public int MenuItemId { get; set; }
        public DateTime Date { get; set; }
        public int OrderCount { get; set; }

        public MenuItem MenuItem { get; set; }
    }
}
