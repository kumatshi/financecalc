namespace RestaurantApp
{
    public class Order
    {
        public int OrderId { get; set; }
        public string DishName { get; set; }
        public int Quantity { get; set; }
        public string Client { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; }
    }
}