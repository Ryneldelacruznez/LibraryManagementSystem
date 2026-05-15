using LibraryManagementSystem.Features.Data;
using LibraryManagementSystem.Features.Data.Models;
using LibraryManagementSystem.Features.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Features.Repositories.Implementations
{
    public class BorrowRepository : BaseRepository<Borrow>, IBorrowRepository
    {
        public BorrowRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Borrow>> GetBorrowsWithDetailsAsync()
        {
            return await _dbSet
                .Include(b => b.Book)
                .Include(b => b.User)
                .OrderByDescending(b => b.BorrowedAt)
                .ToListAsync();
        }
    }
}
