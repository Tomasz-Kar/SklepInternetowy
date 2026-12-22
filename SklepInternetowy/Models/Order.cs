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

        public required int Id { get; set; }
        public required int UserId { get; set; }
        public required ApplicationUser User { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public OrderStatus Status { get; set; } = OrderStatus.Received;
        //address

    }
}
