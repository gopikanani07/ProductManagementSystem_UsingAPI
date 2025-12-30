using ProductManagementSystem_UsingAPI.Models;

namespace ProductManagementSystem_UsingAPI.Interfaces
{
    public interface IPartyService
    {
        Task<List<PartyDto>> GetAllAsync();
        Task<PartyDto?> GetByIdAsync(int id);
        Task CreateAsync(PartyDto dto);
        Task UpdateAsync(int id, PartyDto dto);
        Task DeleteAsync(int id);
        Task<int> GetCountAsync();
    }
}
