using ProductManagementSystem_UsingAPI.Models;

namespace ProductManagementSystem_UsingAPI.Interfaces
{
    public interface IInvoiceService
    {
        Task<List<InvoiceDto>> GetAllAsync();
        Task CreateAsync(InvoiceRequestDto dto);
        Task UpdateAsync(int id, InvoiceRequestDto dto);
        Task DeleteAsync(int id);
        Task<List<InvoiceDto>> GetInvoicesByPartyAsync(int partyId);
    }

}
