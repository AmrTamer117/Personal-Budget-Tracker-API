using Azure.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Personal_Budget_Tracker_Api.DTO;
using Personal_Budget_Tracker_Api.Entity;
using Personal_Budget_Tracker_Api.Model;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Security;
using Personal_Budget_Tracker_Api.Cache;

namespace Personal_Budget_Tracker_Api.Services
{
    public class AuthService(DBContext context , IConfiguration configuration , ICacheService cache) : IAuthService
    {
        private readonly ICacheService cache = cache;

        public async Task<TokenRequestDTO> LoginAsync(LoginDTO request)
        {
            User user = await GetUserByEmail(request.Email);

            return await Create_TokenDTOAsync(user);
            
        }

        public async Task<TokenRequestDTO> RefreshToken(RefreshTokenRequestDto request)
        {
            var user = await ValidateRefreshToken(request.UserId, request.RefreshToken);
            if(user is null)
            {
                return null;
            }
            return await Create_TokenDTOAsync(user);
            
        }
        private async Task<User> ValidateRefreshToken(Guid id , string Refreshtoken)
        {
            var user = await  GetUserByid(id);
            if (user == null || user.Expired < DateTime.UtcNow || user.RefreshToken != Refreshtoken) {
                return null;
            }
            return user;

        }
        private async Task<TokenRequestDTO> Create_TokenDTOAsync(User user)
        {
            return new TokenRequestDTO()
            {
                AccessToken = Create_Token(user),
                RefreshToken = await CreateandSaveAsync_refresh_Token(user)
            };
        }
        private string Create_refresh_Token()
        {
            var Randomkey = new byte[32];
            var gen_key = RandomNumberGenerator.Create();
            gen_key.GetBytes(Randomkey);
            return Convert.ToBase64String(Randomkey);

        }
        private async Task<string> CreateandSaveAsync_refresh_Token(User user)
        {
            var refreshToken = Create_refresh_Token();
            user.RefreshToken = refreshToken;
            user.Expired = DateTime.UtcNow.AddDays(7);
            await context.SaveChangesAsync();
            return refreshToken;

        }

        public async Task<RegisterDTO> RegisterAsync(RegisterDTO request)
        {
            var password = request.Password;
            string hashedpassword = BCrypt.Net.BCrypt.HashPassword(password);
            
            User user = new User() { 
            Email = request.Email,
            PasswordHashed = hashedpassword,
            FName = request.FName,
            LName = request.LName
            };
            context.users.Add(user);
            await context.SaveChangesAsync();

            return (new RegisterDTO() { 
                Email = user.Email,
                Password = user.PasswordHashed,
                FName = user.FName,
                LName = user.LName
                
            });

        }
        private string Create_Token(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration.GetValue<string>("AppSettings:Key")));
            
            var claims = new List<Claim> {
               new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
               new Claim(ClaimTypes.Role,user.Role)
            };
            var token = new JwtSecurityToken(
                issuer: configuration.GetValue<string>("AppSettings:issuer"),
                audience: configuration.GetValue<string>("AppSettings:audience"),
                claims: claims,
                expires:DateTime.UtcNow.AddMinutes(15.0),
                signingCredentials: new SigningCredentials(key,SecurityAlgorithms.HmacSha256)

                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<bool> is_Password_correct(string Email,string password)
        {
            string passwordhashed = await GetPasswordHashed(Email);
            if (passwordhashed == null) return false;
            if (BCrypt.Net.BCrypt.Verify(password, passwordhashed))
            {

                return true;

            }
            return false;
        }
        public async Task<User> GetUserByEmail(string Email)
        {
            return await context.users.FirstOrDefaultAsync(u => u.Email == Email);
        }
        public async Task<bool> is_Email_Exsist(string Email)
        {
          User user = await GetUserByEmail(Email);
            if(user  == null)
            {
                return false;

            }
            return true;
        }

        public async Task<string> GetPasswordHashed(string Email)
        {
            
            User user = await GetUserByEmail(Email);
            if (user == null) return "";
            return user.PasswordHashed;
        }

        public async Task<bool> LogOut(Guid id)
        {
            var user = await GetUserByid(id);
            if (user is null) return false;
            user.Expired = DateTime.UtcNow;
            user.RefreshToken = null;
            await context.SaveChangesAsync();

            var key = $"Logedout_{id}";
            await cache.SetByKeyAsync<bool>(key, true, DateTime.UtcNow.AddMinutes(15));

            return true;
        }

        public async Task<User> GetUserByid(Guid id)
        {
            return await context.users.FirstOrDefaultAsync(u => u.Id == id);
        }
    }
}
