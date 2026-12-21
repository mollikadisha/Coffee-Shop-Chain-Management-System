using System;

namespace CoffeeShopChain.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentMethod { get; set; }
        public string Status { get; set; }

        public Order()
        {
            OrderDate = DateTime.Now;
            Status = "Completed";
        }

        public Order(int orderId, int customerId, DateTime orderDate, decimal totalAmount, string paymentMethod, string status)
        {
            OrderId = orderId;
            CustomerId = customerId;
            OrderDate = orderDate;
            TotalAmount = totalAmount;
            PaymentMethod = paymentMethod;
            Status = status;
        }
    }
}
