using MusicStream.Api.Models;

namespace MusicStream.Api.Data.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task<bool> ExistsByEmailOrUserNameAsync(string email, string userName);
    Task<User> CreateAsync(User user);
    Task<List<User>> GetAllAsync();
    Task<bool> SetBlockedAsync(int userId, bool isBlocked);
}
