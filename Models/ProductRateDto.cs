namespace ProductManagementSystem_UsingAPI.Models
{
    public class ProductRateDto
    {
        public int? ProductRateId { get; set; }
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public decimal Rate { get; set; }
        public DateOnly EffectiveDate { get; set; }
    }
    public class ProductRateRequestDto
    {

        public int ProductId { get; set; }
        public decimal Rate { get; set; }
        public DateOnly EffectiveDate { get; set; }
    }
}
