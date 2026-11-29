using Dapper;
using Microsoft.Data.SqlClient;
using ProductApi.Models;
using ProductApi.Interfaces;
using System.Data;


namespace ProductApi.Repositories
{
    public class UserRepository :IUserRepository
    {
        private readonly IConfiguration _configuration;

        public UserRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private string GetConnectionString()
        {
            return _configuration.GetConnectionString("DefaultConnection");
        }

        public async Task Register(User user)
        {
            using var connection = new SqlConnection(GetConnectionString());
            await connection.ExecuteAsync("Register", new {user.Username,user.Email, user.Password, user.RoleId},commandType:CommandType.StoredProcedure);
        }

        public async Task<User?>GetUser(string usernameOrEmail)
        {
            using var connection = new SqlConnection(GetConnectionString());
            return await connection.QueryFirstOrDefaultAsync<User>("GetUser", new
            {
                UsernameOrEmail = usernameOrEmail
            }, commandType: CommandType.StoredProcedure);
        }
        public async Task UpdateRefreshToken(User user)
        {
            using var connection = new SqlConnection(GetConnectionString());
            await connection.ExecuteAsync("UpdateRefreshToken", new { user.Id, user.RefreshToken, user.RefreshTokenExpiryTime},commandType:CommandType.StoredProcedure);
        }
        public async Task<User?>GetUserByRefreshToken(string refreshToken)
        {
            using var connection = new SqlConnection(GetConnectionString());
            return await connection.QueryFirstOrDefaultAsync<User>("GetUserByRefreshToken", new
            {
                RefreshToken = refreshToken
            },commandType:CommandType.StoredProcedure);
        }

        public async Task UpdatePassword(string email, string password)
        {
            using var connection = new SqlConnection(GetConnectionString());
            await connection.ExecuteAsync("UpdatePassword", new { Email = email, Password = password }, commandType: CommandType.StoredProcedure);
        }
    }
}