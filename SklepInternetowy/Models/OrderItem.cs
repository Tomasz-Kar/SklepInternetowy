namespace SklepInternetowy.Models
{
    public class OrderItem
    {
        public required int Id { get; set; }
        public required int OrderId { get; set; }
        public required int ProductId { get; set; }
        public required int Quantity { get; set; }
    }
}
