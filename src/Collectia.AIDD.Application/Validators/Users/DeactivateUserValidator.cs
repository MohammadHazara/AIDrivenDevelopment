using Collectia.AIDD.Application.UseCases.Users.Commands;
using FluentValidation;

namespace Collectia.AIDD.Application.Validators.Users;

public class DeactivateUserValidator : AbstractValidator<DeactivateUserCommand>
{
    public DeactivateUserValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required");

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Deactivation reason is required")
            .MaximumLength(500).WithMessage("Reason cannot exceed 500 characters");
    }
}
