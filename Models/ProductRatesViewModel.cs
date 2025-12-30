namespace ProductManagementSystem_UsingAPI.Models
{
    public class ProductRatesViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public List<ProductRateDto> Rates { get; set; } = new();
    }

}
