using Generics.Models;

namespace Generics.Data.Contracts;

public interface IUserRepository
{
    Task<int> CreateUserAsync(User user);
    Task<User?> GetUserByIdAsync(int id);
    Task<User?> GetUserByEmailAsync(string email);
}
