using ProductManagementSystem_UsingAPI.Models;

namespace ProductManagementSystem_UsingAPI.Interfaces
{
    public interface IProductService
    {
        Task<List<ProductDto>> GetAllAsync();
        Task<ProductDto> GetByIdAsync(int id);
        Task<ProductDto> CreateAsync(ProductDto productDto);
        Task<ProductDto> UpdateAsync(int id, ProductDto productDto);
        Task DeleteAsync(int id);
        Task<int> GetCountAsync();
    }

}
