using FluentValidation;
using Personal_Budget_Tracker_Api.DTO;
using Personal_Budget_Tracker_Api.Entity;
using Personal_Budget_Tracker_Api.Model;
using Personal_Budget_Tracker_Api.Services;
using System.Security.Claims;
using BCrypt.Net;


namespace Personal_Budget_Tracker_Api.Validators
{
    public class LoginValidator:AbstractValidator<LoginDTO>
    {
        private readonly IAuthService authService;

        public LoginValidator(IAuthService authService)
        {
            this.authService = authService;

            RuleFor(u => u.Email).NotEmpty().EmailAddress().MustAsync(async (email, CancellationToken) =>
            {
                var exsist = await authService.is_Email_Exsist(email);
                return exsist;

            }).WithMessage("Email is not found or wrong.");

            RuleFor(u => u.Password).NotEmpty().MustAsync(async (user, password, CancellationToken) =>
            {
                var passwordhashed = await authService.GetPasswordHashed(user.Email);
                if (string.IsNullOrEmpty(passwordhashed)) return false;
                if (BCrypt.Net.BCrypt.Verify(password, passwordhashed))
                {
                    return true;
                }

                return false;


            }).WithMessage("Password is wrong.");

        }
    }
}
