using eCommerce.Core.DTO;
using eCommerce.Core.Repository;
using FluentValidation;

namespace eCommerce.Core.Validators
{
    public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
    {
        private readonly IUserRepository _userRepository;

        public RegisterRequestValidator(IUserRepository userRepository)
        {
            _userRepository = userRepository;

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format")
                .MaximumLength(100).WithMessage("Email cannot exceed 100 characters")
                .MustAsync(BeUniqueEmail).WithMessage("Email is already registered");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required")
                .MinimumLength(8).WithMessage("Password must be at least 8 characters long")
                .MaximumLength(255).WithMessage("Password cannot exceed 255 characters")
                .Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter")
                .Matches(@"[a-z]").WithMessage("Password must contain at least one lowercase letter")
                .Matches(@"[0-9]").WithMessage("Password must contain at least one digit")
                .Matches(@"[\W_]").WithMessage("Password must contain at least one special character");

            RuleFor(x => x.PersonName)
                .NotEmpty().WithMessage("Person name is required")
                .MaximumLength(100).WithMessage("Person name cannot exceed 100 characters")
                .Matches(@"^[a-zA-Z\s]+$").WithMessage("Person name can only contain letters and spaces");

            RuleFor(x => x.Gender)
                .IsInEnum().WithMessage("Invalid gender option")
                .NotEqual(GenderOptions.Options).WithMessage("Please select a valid gender");
        }

        private async Task<bool> BeUniqueEmail(string? email, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(email))
                return true;

            return !await _userRepository.EmailExistsAsync(email);
        }
    }
}
