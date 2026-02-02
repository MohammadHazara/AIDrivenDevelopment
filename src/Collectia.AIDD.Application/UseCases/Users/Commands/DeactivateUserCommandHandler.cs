using Collectia.AIDD.Application.Interfaces.Repositories;
using Collectia.AIDD.Domain.ValueObjects;
using Collectia.AIDD.Shared.Common;
using MediatR;

namespace Collectia.AIDD.Application.UseCases.Users.Commands;

public class DeactivateUserCommandHandler(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork
) : IRequestHandler<DeactivateUserCommand, Result>
{
    public async Task<Result> Handle(
        DeactivateUserCommand request,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
            return Result.Failure("User not found");

        // Check if this is the last admin
        var isLastAdmin = false;
        if (user.Role == UserRole.Admin)
        {
            var activeAdminCount = await userRepository.CountActiveAdminsAsync(cancellationToken);
            isLastAdmin = activeAdminCount <= 1;
        }

        var deactivateResult = user.Deactivate(request.Reason, isLastAdmin);
        if (deactivateResult.IsFailure)
            return deactivateResult;

        userRepository.Update(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
