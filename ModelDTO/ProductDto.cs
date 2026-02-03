namespace ProductCategoryAPI.Model
{
    public class ProductDto
    {
        public int ProductId { get; set; }
        public int CategoryId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }

        //public CategoryDto Category { get; set; }
    }
}
