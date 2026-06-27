namespace Generics.Services.Contracts;

public interface IUserService
{
    Task<int> RegisterUserAsync(string username, string email);
}