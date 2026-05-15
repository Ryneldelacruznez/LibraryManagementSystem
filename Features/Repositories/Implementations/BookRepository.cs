using LibraryManagementSystem.Features.Data;
using LibraryManagementSystem.Features.Data.Models;
using LibraryManagementSystem.Features.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Features.Repositories.Implementations
{
    public class BookRepository : BaseRepository<Book>, IBookRepository
    {
        public BookRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Book>> GetBooksWithAuthorsAsync()
        {
            return await _dbSet.Include(b => b.Author).ToListAsync();
        }

        public async Task<Book?> GetBookWithAuthorByIdAsync(int id)
        {
            return await _dbSet.Include(b => b.Author).FirstOrDefaultAsync(b => b.Id == id);
        }
    }
}
