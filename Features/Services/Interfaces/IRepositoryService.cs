using LibraryManagementSystem.Features.Data.Models;

namespace LibraryManagementSystem.Features.Services.Interfaces
{
    public interface IRepositoryService
    {
        Task<List<Repository>> GetAllAsync();
        Task<Repository?> GetByIdAsync(int id);
        Task<Repository> CreateAsync(Repository repo);
        Task DeleteAsync(int id);
    }
}
