using ProductManagementSystem_UsingAPI.Models;

namespace ProductManagementSystem_UsingAPI.Interfaces
{
    public interface IProductRateService
    {
        Task<List<ProductRateDto>> GetAllAsync();
        Task<ProductRateDto?> GetByIdAsync(int id);
        Task CreateAsync(ProductRateRequestDto dto);
        Task UpdateAsync(int id, ProductRateRequestDto dto);
        Task DeleteAsync(int id);

     
        Task<List<ProductRateDto>> GetByProductIdAsync(int productId);
        Task<ProductRateDto?> GetLatestByProductIdAsync(int productId);
    }
}
