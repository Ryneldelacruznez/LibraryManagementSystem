using LibraryManagementSystem.Features.Data.Models;

namespace LibraryManagementSystem.Features.Repositories.Interfaces
{
    public interface IBookRepository : IBaseRepository<Book>
    {
        Task<IEnumerable<Book>> GetBooksWithAuthorsAsync();
        Task<Book?> GetBookWithAuthorByIdAsync(int id);
    }
}
