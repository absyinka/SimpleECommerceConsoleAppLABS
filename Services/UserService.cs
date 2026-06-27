using System.Text.RegularExpressions;
using Generics.Data.Contracts;
using Generics.Models;
using Generics.Services.Contracts;

namespace Generics.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<int> RegisterUserAsync(string username, string email)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            throw new ArgumentException("Username is required.");
        }

        if (!Regex.IsMatch(email, @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$"))
        {
            throw new ArgumentException("Invalid email format.");
        }

        var existingUser = await _userRepository.GetUserByEmailAsync(email);

        if (existingUser is not null)
        {
            throw new InvalidOperationException("A user with this email already exists.");
        }

        return await _userRepository.CreateUserAsync(new User { Username = username, Email = email });
    }
}