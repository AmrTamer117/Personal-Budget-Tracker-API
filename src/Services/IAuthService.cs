using Personal_Budget_Tracker_Api.DTO;
using Personal_Budget_Tracker_Api.Model;

namespace Personal_Budget_Tracker_Api.Services
{
    public interface IAuthService
    {
        public Task<TokenRequestDTO> LoginAsync(LoginDTO user);
        public Task<RegisterDTO> RegisterAsync(RegisterDTO user);
        public Task<TokenRequestDTO> RefreshToken(RefreshTokenRequestDto request);
        public Task<bool> is_Password_correct(string Email,string password);
        public Task<bool> is_Email_Exsist(string Email);
        public Task<string> GetPasswordHashed(string Email);
        public Task<User> GetUserByEmail(string Email);
        public Task<User> GetUserByid(Guid id);
        public Task<bool> LogOut(Guid id);
    }
}
