namespace SklepInternetowy.Models
{
    public class Product
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public required decimal Price { get; set; }
        public int Stock { get; set; } = 0;
    }
}
