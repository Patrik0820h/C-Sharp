namespace Webshop.DTO
{
    public class OrderItem
    {
        public Order Order {  get; set; }
        public Product Product { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public OrderItem(Order order, Product product, int quantity, decimal unitPrice)
        {
            Order = order;
            Product = product;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }
    }
}
