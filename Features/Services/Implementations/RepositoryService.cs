using LibraryManagementSystem.Features.Data;
using LibraryManagementSystem.Features.Data.Models;
using LibraryManagementSystem.Features.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Features.Services.Implementations
{
    public class RepositoryService : IRepositoryService
    {
        private readonly AppDbContext _db;

        public RepositoryService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<Repository>> GetAllAsync()
        {
            return await _db.Set<Repository>().OrderByDescending(r => r.CreatedAt).ToListAsync();
        }

        public async Task<Repository?> GetByIdAsync(int id)
        {
            return await _db.Set<Repository>().FindAsync(id);
        }

        public async Task<Repository> CreateAsync(Repository repo)
        {
            _db.Set<Repository>().Add(repo);
            await _db.SaveChangesAsync();
            return repo;
        }

        public async Task DeleteAsync(int id)
        {
            var r = await _db.Set<Repository>().FindAsync(id);
            if (r != null)
            {
                _db.Set<Repository>().Remove(r);
                await _db.SaveChangesAsync();
            }
        }
    }
}
