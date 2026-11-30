namespace Webshop.DTO
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string Email { get; set; }
        public string CustomerName { get; set; }
        public string City { get; set; }
        public List<Order> Orders { get; set; } = new List<Order>();

        public Customer(string email, string customerName, string city)
        {
            Email = email;
            CustomerName = customerName;
            City = city;
        }
    }
}
