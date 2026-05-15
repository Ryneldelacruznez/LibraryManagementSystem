using LibraryManagementSystem.Features.Data.Models;

namespace LibraryManagementSystem.Features.Services.Interfaces
{
    public interface IBorrowService
    {
        Task<List<Borrow>> GetBorrowsAsync();
        Task<bool> CreateBorrowAsync(int bookId, int userId, int quantity);
        Task<bool> ReturnBookAsync(int borrowId);
    }
}
