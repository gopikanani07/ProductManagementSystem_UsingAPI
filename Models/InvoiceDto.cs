namespace ProductManagementSystem_UsingAPI.Models
{
    public class InvoiceDto
    {
        public int InvoiceId { get; set; }
        public string PartyName { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Rate { get; set; }
        public decimal TotalAmount { get; set; }
    }
    public class InvoiceRequestDto
    {
        public int PartyId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
