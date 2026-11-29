using Microsoft.AspNetCore.Mvc;
using ProductApi.Interfaces;
using Microsoft.AspNetCore.Authorization;
using ProductApi.DTOs;
using Asp.Versioning;

namespace ProductApi.Controllers
{
    //[Authorize]
    [ApiController]
    [ApiVersion(1.0)]
    [ApiVersion(2.0)]
    [Route("api/v{version:apiVersion}/[controller]")]

    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(Register register)
        {
            await _userService.Register(register);
            return Ok("user registered successfully");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(Login login)
        {
            var token = await _userService.Login(login);

            if (token == null)
            {
                return Unauthorized("invalid username or password");
            }
            return Ok(token);
        }

        [Authorize]
        [HttpPost("register-role/{roleId}")]
        public async Task <IActionResult> RegisterRole(CreateUserDto req, int roleId)
        {
            if(roleId<2 || roleId > 4)
            {
                return BadRequest("invalid RoleId");
            }
            await _userService.CreateUser(req, roleId);
            return Ok("otp has been sent");
        }

        [HttpPost("complete-user-creation")]
        public async Task <IActionResult> CompleteUserCreation(CompleteUserCreationDto req)
        {
            await _userService.CompleteUserCreation(req);
            return Ok(new
            {
                message = "Account created successfully.Please login."
            });
        }


        [HttpPost("refresh")]
        public async Task <IActionResult> RefreshToken(RefreshTokenRequest request)
        {
            var result = await _userService.RefreshToken(request);
            if (result == null)
            {
                return Unauthorized("invalid refresh token");
            }
            return Ok(result);
        }

        [HttpPost("forgot-password")]
        public async Task <IActionResult> ForgotPassword(ForgotPasswordDto req)
        {
            await _userService.ForgetPassword(req);
            return Ok(new
            {
                message = "an otp has been sent on the registered email."
            });
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp(VerifyOtpDto req)
        {
            var resetToken = await _userService.VerifyOtp(req);
            if (resetToken==null)
            {
                return BadRequest(new
                {
                    message = "invalid otp"
                });
            }
            return Ok(new
            {
                message = "otp verified successfully",
                resetToken
            });
        }

        [HttpPost("reset-password")]
        public async Task <IActionResult> ResetPassword(ResetPasswordDto req)
        {
            await _userService.ResetPassword(req);
            return Ok(new
            {
                message = "password reset successfully"
            });
        }

        [HttpPost("verify-user-otp")]
        public async Task <IActionResult> VerifyUserOtp(VerifyUserOtpDto req)
        {
            var isValid = await _userService.VerifyUserOtp(req);
            if (!isValid)
            {
                return BadRequest(new
                {
                    message = "invalid otp"
                });
            }
            return Ok("otp verified successfully");
        }
    }
}
