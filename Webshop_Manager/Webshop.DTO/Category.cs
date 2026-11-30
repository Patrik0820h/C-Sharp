namespace Webshop.DTO
{
    public class Category
    {
        public int CategoryId {  get; set; }
        public string CategoryName { get; set; }

        public List<Product> Products { get; set; } = new();

        public Category(int categoryId, string categoryName)
        {
            CategoryId = categoryId;
            CategoryName = categoryName;
        }
    }
}
