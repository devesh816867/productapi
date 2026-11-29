using ProductApi.Models;

namespace ProductApi.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetUser(string usernameOrEmail);
        Task Register(User user);
        Task UpdateRefreshToken(User user);
        Task<User?>GetUserByRefreshToken(string refreshToken);
        Task UpdatePassword(string email, string password);

    }
}
