namespace Webshop.DTO
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public string Unit {  get; set; }
        public decimal ListPrice { get; set; }

        public Product(string productCode, string productName, string category, string unit, decimal listPrice)
        {
            ProductCode = productCode;
            ProductName = productName;
            Category = category;
            Unit = unit;
            ListPrice = listPrice;
        }
    }
}
