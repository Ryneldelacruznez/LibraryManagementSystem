using LibraryManagementSystem.Features.Data.Models;

namespace LibraryManagementSystem.Features.Repositories.Interfaces
{
    public interface IBorrowRepository : IBaseRepository<Borrow>
    {
        Task<IEnumerable<Borrow>> GetBorrowsWithDetailsAsync();
    }
}
