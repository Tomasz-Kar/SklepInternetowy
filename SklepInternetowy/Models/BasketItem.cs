using System.ComponentModel.DataAnnotations;

namespace SklepInternetowy.Models
{
    public class BasketItem
    {
        public int Id { get; set; }
        public String? UserId { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
        [Display(Name = "Ilość")]
        public int Quantity { get; set; }

    }
}
