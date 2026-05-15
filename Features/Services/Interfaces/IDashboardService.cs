using LibraryManagementSystem.Features.Data.Models;

namespace LibraryManagementSystem.Features.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardStats> GetStatsAsync();
        Task<List<RecentActivity>> GetRecentActivitiesAsync(int count = 5);
    }

    public class DashboardStats
    {
        public int UsersCount { get; set; }
        public int BooksCount { get; set; }
        public int ActiveBorrowsCount { get; set; }
        public int AuthorsCount { get; set; }
    }

    public class RecentActivity
    {
        public DateTime When { get; set; }
        public string? User { get; set; }
        public string? Action { get; set; }
    }
}
