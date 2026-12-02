namespace WebShop.WinForms
{
    public class CategoryRow
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; } = "";
    }

    public class ProductRow
    {
        public int ProductID { get; set; }
        public string ProductCode { get; set; } = "";
        public string ProductName { get; set; } = "";
        public int CategoryID { get; set; }
        public string Unit { get; set; } = "";
        public decimal ListPrice { get; set; }
    }

    public class CustomerRow
    {
        public int CustomerID { get; set; }
        public string Email { get; set; } = "";
        public string CustomerName { get; set; } = "";
        public string City { get; set; } = "";
    }

    public class OrderRow
    {
        public int OrderID { get; set; }
        public string OrderNumber { get; set; } = "";
        public DateTime OrderDate { get; set; }
        public int CustomerID { get; set; }
        public string Status { get; set; } = "";
    }

    public class OrderItemRow
    {
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}