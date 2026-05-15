using LibraryManagementSystem.Features.Data.Models;
using Microsoft.AspNetCore.Identity;
using LibraryManagementSystem.Features.Repositories.Interfaces;

namespace LibraryManagementSystem.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IAuthorRepository _authorRepository;
        private readonly PasswordHasher<User> _pwHasher = new PasswordHasher<User>();

        public AuthService(IUserRepository userRepository, IAuthorRepository authorRepository)
        {
            _userRepository = userRepository;
            _authorRepository = authorRepository;
        }

        public async Task<User?> AuthenticateAsync(string email, string password)
        {
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null || string.IsNullOrEmpty(user.Password))
                return null;

            var result = _pwHasher.VerifyHashedPassword(user, user.Password, password);
            return result == PasswordVerificationResult.Success ? user : null;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _userRepository.GetByEmailAsync(email);
        }

        public async Task<List<User>> GetUsersAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return users.ToList();
        }

        public async Task CreateUserAsync(User user, string password)
        {
            user.Password = _pwHasher.HashPassword(user, password);
            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();
        }

        // Simple seed helper for development
        public async Task EnsureSeedUserAsync()
        {
            var authors = await _authorRepository.GetAllAsync();
            if (!authors.Any())
            {
                await _authorRepository.AddAsync(new Author { Name = "J.R.R. Tolkien" });
                await _authorRepository.AddAsync(new Author { Name = "Robert C. Martin" });
                await _authorRepository.AddAsync(new Author { Name = "J.K. Rowling" });
                await _authorRepository.SaveChangesAsync();
            }

            var users = await _userRepository.GetAllAsync();
            if (!users.Any())
            {
                var u = new User { FirstName = "Admin", LastName = "User", Email = "admin@example.com", Role = "Admin" };
                await CreateUserAsync(u, "Password123!");
            }
        }
    }
}