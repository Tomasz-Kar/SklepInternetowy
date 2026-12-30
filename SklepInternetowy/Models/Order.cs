using SklepInternetowy.Data;
using System.ComponentModel.DataAnnotations;

namespace SklepInternetowy.Models
{
    public class Order
    {
        public enum OrderStatus
        {
            Przyjęte,
            Wysłane,
            Skończone,
            Anulowane,

        }

        public int Id { get; set; }
        public string? UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;
        [Display(Name = "Data utworzenia")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        [Display(Name = "Status")]
        public OrderStatus Status { get; set; } = OrderStatus.Przyjęte;

    }
}
