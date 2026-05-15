using LibraryManagementSystem.Features.Services.Interfaces;
using LibraryManagementSystem.Features.Repositories.Interfaces;

namespace LibraryManagementSystem.Features.Services.Implementations
{
    public class DashboardService : IDashboardService
    {
        private readonly IUserRepository _userRepository;
        private readonly IBookRepository _bookRepository;
        private readonly IBorrowRepository _borrowRepository;
        private readonly IAuthorRepository _authorRepository;

        public DashboardService(
            IUserRepository userRepository, 
            IBookRepository bookRepository, 
            IBorrowRepository borrowRepository, 
            IAuthorRepository authorRepository)
        {
            _userRepository = userRepository;
            _bookRepository = bookRepository;
            _borrowRepository = borrowRepository;
            _authorRepository = authorRepository;
        }

        public async Task<DashboardStats> GetStatsAsync()
        {
            var users = await _userRepository.GetAllAsync();
            var books = await _bookRepository.GetAllAsync();
            var activeBorrows = await _borrowRepository.FindAsync(b => b.ReturnedAt == null);
            var authors = await _authorRepository.GetAllAsync();

            return new DashboardStats
            {
                UsersCount = users.Count(),
                BooksCount = books.Sum(b => b.Quantity) + activeBorrows.Sum(b => b.Quantity),
                ActiveBorrowsCount = activeBorrows.Sum(b => b.Quantity),
                AuthorsCount = authors.Count()
            };
        }

        public async Task<List<RecentActivity>> GetRecentActivitiesAsync(int count = 5)
        {
            var borrows = await _borrowRepository.GetBorrowsWithDetailsAsync();
            var recentBorrows = borrows.Take(count);

            return recentBorrows.Select(b => new RecentActivity
            {
                When = b.BorrowedAt,
                User = b.User?.Email ?? "Unknown",
                Action = $"Borrowed {b.Quantity}x '{b.Book?.Title ?? "Unknown Book"}'"
            }).ToList();
        }
    }
}
