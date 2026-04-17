using FluentValidation;
using Personal_Budget_Tracker_Api.Services;
using Personal_Budget_Tracker_Api.DTO;

namespace Personal_Budget_Tracker_Api.Validators
{
    public class RegisterValidator : AbstractValidator<RegisterDTO>
    {
        private readonly IAuthService _authService;

        public RegisterValidator(IAuthService authService)
        {
            _authService = authService;

            RuleFor(u => u.Email)
                .NotEmpty()
                .MustAsync(async (email, cancellationToken) =>
                {
                    bool exists = await _authService.is_Email_Exsist(email);
                    return !exists;
                })
                .EmailAddress()
                .WithMessage("Email already exists.");
            RuleFor(u => u.Password).NotEmpty().MinimumLength(8);
           
        }
    }
}