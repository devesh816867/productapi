using ProductApi.DTOs;
//using ProductApi.Models;

namespace ProductApi.Interfaces
{
    public interface IUserService
    {
        Task Register(Register register, int? roleId=null);
        Task<TokenResponse?> Login(Login login);
        Task CreateUser(CreateUserDto req, int roleId);
        Task CompleteUserCreation(CompleteUserCreationDto req);
        Task<TokenResponse?> RefreshToken(RefreshTokenRequest request);
        Task ForgetPassword(ForgotPasswordDto req);
        Task<string?> VerifyOtp(VerifyOtpDto req);
        Task <bool>VerifyUserOtp(VerifyUserOtpDto req);
        Task ResetPassword(ResetPasswordDto req);
    }
}
