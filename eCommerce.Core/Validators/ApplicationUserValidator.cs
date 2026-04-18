using eCommerce.Core.Entities;
using FluentValidation;

namespace eCommerce.Core.Validators
{
    public class ApplicationUserValidator : AbstractValidator<ApplicationUser>
    {
        public ApplicationUserValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("User ID is required");

            RuleFor(x => x.PersonName)
                .NotEmpty().WithMessage("Person name is required")
                .MaximumLength(100).WithMessage("Person name cannot exceed 100 characters")
                .Matches(@"^[a-zA-Z\s]+$").WithMessage("Person name can only contain letters and spaces");

            RuleFor(x => x.Gender)
                .NotEmpty().WithMessage("Gender is required")
                .MaximumLength(20).WithMessage("Gender cannot exceed 20 characters")
                .Must(BeValidGender).WithMessage("Gender must be Male, Female, or Options");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format")
                .MaximumLength(100).WithMessage("Email cannot exceed 100 characters");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters long")
                .MaximumLength(255).WithMessage("Password cannot exceed 255 characters");
        }

        private bool BeValidGender(string? gender)
        {
            if (string.IsNullOrEmpty(gender))
                return false;

            var validGenders = new[] { "Male", "Female", "Options" };
            return validGenders.Contains(gender, StringComparer.OrdinalIgnoreCase);
        }
    }
}
