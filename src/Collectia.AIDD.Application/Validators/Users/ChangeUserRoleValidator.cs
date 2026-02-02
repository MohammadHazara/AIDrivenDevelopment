using Collectia.AIDD.Application.UseCases.Users.Commands;
using Collectia.AIDD.Domain.ValueObjects;
using FluentValidation;

namespace Collectia.AIDD.Application.Validators.Users;

public class ChangeUserRoleValidator : AbstractValidator<ChangeUserRoleCommand>
{
    public ChangeUserRoleValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required");

        RuleFor(x => x.NewRole)
            .IsInEnum().WithMessage("Invalid role specified")
            .Must(role => Enum.IsDefined(typeof(UserRole), role))
            .WithMessage("Role must be a valid UserRole value");
    }
}
