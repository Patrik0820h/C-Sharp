namespace Webshop.DTO
{
    public class Order
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public Customer Customer {  get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();

        public Order(string orderNumber, DateTime orderDate, Customer customer)
        {
            OrderNumber = orderNumber;
            OrderDate = orderDate;
            Customer = customer;
        }
    }
}
