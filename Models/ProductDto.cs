namespace ProductManagementSystem_UsingAPI.Models
{
    public class ProductDto
    {
        public int? ProductId { get; set; }
        public string ProductName { get; set; }
        public string Discription { get; set; }
        public decimal LatestRate { get; set; }
    }
}
