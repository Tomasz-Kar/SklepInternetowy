namespace SklepInternetowy.Models
{
    public class OrderDetailsViewModel
    {
        public required Order Order { get; set; }
        public required List<OrderItem> Items { get; set; }
    }
}
