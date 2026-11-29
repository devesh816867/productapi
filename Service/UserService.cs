using ProductApi.Models;
using ProductApi.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using ProductApi.DTOs;
using System.Security.Cryptography;
using ProductApi.Exceptions;


namespace ProductApi.Service
{
    public class UserService:IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly ICacheService _cacheService;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly EmailService _emailService;

        public UserService(IUserRepository userRepository,ICacheService cacheService, IConfiguration configuration,IHttpContextAccessor httpContextAccessor,EmailService emailService)
        {
            _userRepository = userRepository;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
            _cacheService = cacheService;
            _emailService = emailService;
        }

        public async Task Register(Register register, int?roleId=null)
        {
            var user = new User
            {
                Username = register.Username,
                Email=register.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(register.Password)
            };

            if (roleId == null)
            {
                user.RoleId = (int)Role.User;
                await _userRepository.Register(user);
                return;
            }
            /*
            var roleClaim = _httpContextAccessor.HttpContext?.User.FindFirst("RoleId");

            if (roleClaim == null)
            {
                throw new Exception("unauthorized");
            }

            int currentRoleId = int.Parse(roleClaim.Value); //RoleId of loggedin user(extracted from jwt claim)

            if(currentRoleId == (int)Role.SuperAdmin)
            {
                if(roleId.Value==(int)Role.StateAdmin || roleId.Value==(int)Role.Admin || roleId.Value == (int)Role.User)
                {
                    user.RoleId = roleId.Value;
                }
            }

            else if(currentRoleId == (int)Role.StateAdmin)
            {
                if(roleId.Value==(int)Role.Admin || roleId.Value == (int)Role.User)
                {
                    user.RoleId = roleId.Value;
                }
            }

            else if (currentRoleId == (int)Role.Admin)
            {
                if(roleId.Value == (int)Role.User)
                {
                    user.RoleId = roleId.Value;
                }
            }

            else
            {
                throw new Exception("you are not allowed");
            } */

            await _userRepository.Register(user);

        }

       
        public async Task<TokenResponse?>Login(Login login)
        {
            var user =  await _userRepository.GetUser(login.UsernameOrEmail);
            if (user == null)
            {
                return null;
            }
            if (!BCrypt.Net.BCrypt.Verify(login.Password, user.Password))
            {
                return null;
            }
            var accessToken =  GenerateAccessToken(user);

            var refreshToken = GenerateRefreshToken();
            var refreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = refreshTokenExpiryTime;

            await _userRepository.UpdateRefreshToken(user);

            return new TokenResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }

        //create user
        public async Task CreateUser(CreateUserDto req,int roleId)
        {
            var roleClaim = _httpContextAccessor.HttpContext?.User.FindFirst("RoleId");

            if (roleClaim == null)
            {
                throw new ApiException("unaothorized", 401);
            }
            var currentRoleId = int.Parse(roleClaim.Value);

            if (currentRoleId >= roleId)
            {
                throw new ApiException("not allowed", 401);
            }

            string prefix;

            if (roleId == (int)Role.StateAdmin)
            {
                prefix = "stateadmin";
            }
            else if (roleId == (int)Role.Admin)
            {
                prefix = "admin";
            }
            else if (roleId == (int)Role.User)
            {
                prefix = "user";
            }
            else
            {
                throw new ApiException("invalid", 401);
            }

            var date = DateTime.Now.ToString("yyyyMMdd");
            var randomNumber = Random.Shared.Next(100, 1000);

            var username = $"{prefix}{date}{randomNumber}";  // username creation

            var otp = Random.Shared.Next(100000, 1000000).ToString();
            var expiry = TimeSpan.FromMinutes(30);

            await _cacheService.SetAsync($"user-creation:{req.Email}", otp, expiry);

            await _cacheService.SetAsync($"user-username:{req.Email}",username,expiry);

            await _cacheService.SetAsync($"user-role:{req.Email}", roleId, expiry);

            await _emailService.SendOtp(req.Email,otp,username);
        }

        //complete user creation
        public async Task CompleteUserCreation(CompleteUserCreationDto req)
        {
            var verifiedKey = $"user-verified:{req.Email}";

            var isVerified = await _cacheService.GetAsync<bool>(verifiedKey);

            if (!isVerified)
            {
                throw new ApiException("please verify your otp", 401);
            }

            var usernameKey = $"user-username:{req.Email}";
            var username = await _cacheService.GetAsync<string>(usernameKey);

            var roleKey = $"user-role:{req.Email}";
            var roleId = await _cacheService.GetAsync<int>(roleKey);

            if(username==null || roleId < 2 || roleId > 4)
            {
                throw new ApiException("not found", 400);
            }

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(req.Password);

            //create account in sql server
            await _userRepository.Register(new User
            {
                Username = username,
                Email = req.Email,
                Password = hashedPassword,
                RoleId = roleId
            });

            await _cacheService.RemoveAsync(verifiedKey);
            await _cacheService.RemoveAsync(usernameKey);
            await _cacheService.RemoveAsync(roleKey);
        }

        //jwt generation(access token)
        public string GenerateAccessToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name,user.Username),
                new Claim("RoleId", user.RoleId.ToString()),
                new Claim(ClaimTypes.Role,((Role)user.RoleId).ToString())
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["jwt:Key"]));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials
                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        //refresh token generation

        public string GenerateRefreshToken()
        {
            var random = new byte[64];
            using var a = RandomNumberGenerator.Create();
            a.GetBytes(random);
            return Convert.ToBase64String(random);
        }

        public async Task<TokenResponse?>RefreshToken(RefreshTokenRequest request)
        {
            var user = await _userRepository.GetUserByRefreshToken(request.RefreshToken);
            if(user == null)
            {
                return null;
            }
            if (user.RefreshTokenExpiryTime < DateTime.UtcNow)
            {
                return null;
            }
            var accessToken = GenerateAccessToken(user);

            return new TokenResponse
            {
                AccessToken = accessToken,
                RefreshToken = request.RefreshToken
            };
        }

        public async Task ForgetPassword(ForgotPasswordDto req)
        {
            var otp = Random.Shared.Next(100000, 1000000).ToString();
            var key = $"forgot-password:{otp}";

            await _cacheService.SetAsync(key, req.Email, TimeSpan.FromMinutes(30));

            await _emailService.SendOtp(req.Email, otp);
        }
        
        public async Task<string?> VerifyOtp(VerifyOtpDto req)
        {
            var key = $"forgot-password:{req.Otp}";
            var email = await _cacheService.GetAsync<string>(key); //matches otp and returns email
            if (email == null)
            {
                return null;
            }
            await _cacheService.RemoveAsync(key); //delete otp , cant be reused

            var resetToken = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));
            var resetKey = $"password-reset:{resetToken}";
            await _cacheService.SetAsync(resetKey,email, TimeSpan.FromMinutes(30));

            return resetToken;
        }

        public async Task <bool>VerifyUserOtp(VerifyUserOtpDto req)
        {
            var key = $"user-creation:{req.Email}";
            var storedOtp = await _cacheService.GetAsync<string>(key);

            if(storedOtp==null || storedOtp != req.Otp)
            {
                return false;
            }

            await _cacheService.RemoveAsync(key); //removes otp from redis so that cant be reused
            var verifiedKey = $"user-verified:{req.Email}"; // required by completeUserCreation method
            await _cacheService.SetAsync(verifiedKey, true, TimeSpan.FromMinutes(30));
            return true;
        }

        public async Task ResetPassword(ResetPasswordDto req)
        {
            var resetKey = $"password-reset:{req.ResetToken}";

            var email = await _cacheService.GetAsync<string>(resetKey);

            if(email == null)
            {
                throw new ApiException("invalid reset token", 400);
            }
            var user = await _userRepository.GetUser(email);

            if(user == null)
            {
                throw new ApiException("user not found", 404);
            }
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(req.NewPassword);

            await _userRepository.UpdatePassword(email, hashedPassword);

            await _cacheService.RemoveAsync(resetKey);
        }
    }
}
