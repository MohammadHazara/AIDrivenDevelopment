using Collectia.AIDD.Application.Interfaces.Repositories;
using Collectia.AIDD.Application.Interfaces.Services;
using Collectia.AIDD.Shared.Common;
using MediatR;

namespace Collectia.AIDD.Application.UseCases.Users.Commands;

public class ChangeUserRoleCommandHandler(
    IUserRepository userRepository,
    ICurrentUserService currentUserService,
    IUnitOfWork unitOfWork
) : IRequestHandler<ChangeUserRoleCommand, Result>
{
    public async Task<Result> Handle(
        ChangeUserRoleCommand request,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
            return Result.Failure("User not found");

        var performedByUserId = currentUserService.UserId;
        var changeRoleResult = user.ChangeRole(request.NewRole, performedByUserId);
        
        if (changeRoleResult.IsFailure)
            return changeRoleResult;

        userRepository.Update(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
