using LibraryManagementSystem.Features.Data.Models;

namespace LibraryManagementSystem.Services.Auth
{
    public interface IAuthService
    {
        Task<User?> AuthenticateAsync(string email, string password);
        Task<User?> GetUserByEmailAsync(string email);
        Task<List<User>> GetUsersAsync();
        Task CreateUserAsync(User user, string password);
        Task EnsureSeedUserAsync();
    }
}