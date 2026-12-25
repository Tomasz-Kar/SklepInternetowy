using SklepInternetowy.Data;

namespace SklepInternetowy.Models
{
    public class Order
    {
        public enum OrderStatus
        {
            Received,
            Sent,
            Delivered,
            Completed,
            OnHold,
            Cancelled,

        }

        public int Id { get; set; }
        public string? UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public OrderStatus Status { get; set; } = OrderStatus.Received;

    }
}
