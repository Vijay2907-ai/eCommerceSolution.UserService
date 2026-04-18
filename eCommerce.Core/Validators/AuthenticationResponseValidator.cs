using eCommerce.Core.DTO;
using FluentValidation;

namespace eCommerce.Core.Validators
{
    public class AuthenticationResponseValidator : AbstractValidator<AuthenticationResponse>
    {
        public AuthenticationResponseValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("User ID is required");

            RuleFor(x => x.Email)
                .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email))
                .WithMessage("Invalid email format");

            RuleFor(x => x.PersonName)
                .MaximumLength(100).When(x => !string.IsNullOrEmpty(x.PersonName))
                .WithMessage("Person name cannot exceed 100 characters");

            RuleFor(x => x.Gender)
                .MaximumLength(20).When(x => !string.IsNullOrEmpty(x.Gender))
                .WithMessage("Gender cannot exceed 20 characters");

            RuleFor(x => x.Token)
                .NotEmpty().When(x => x.Success)
                .WithMessage("Token is required for successful authentication");

            RuleFor(x => x.Success)
                .NotNull().WithMessage("Success status is required");
        }
    }
}
