using Collectia.AIDD.Application.Interfaces.Repositories;
using Collectia.AIDD.Application.Interfaces.Services;
using Collectia.AIDD.Domain.ValueObjects;
using Collectia.AIDD.Shared.Common;
using MediatR;

namespace Collectia.AIDD.Application.UseCases.Users.Commands;

public class ChangePasswordCommandHandler(
    IUserRepository userRepository,
    ICurrentUserService currentUserService,
    IPasswordHasher passwordHasher,
    IUnitOfWork unitOfWork
) : IRequestHandler<ChangePasswordCommand, Result>
{
    public async Task<Result> Handle(
        ChangePasswordCommand request,
        CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;
        
        var user = await userRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null)
            return Result.Failure("User not found");

        // Verify current password
        if (!passwordHasher.Verify(request.CurrentPassword, user.PasswordHash.Value))
            return Result.Failure("Current password is incorrect");

        // Verify new password matches confirmation
        if (request.NewPassword != request.ConfirmNewPassword)
            return Result.Failure("New password and confirmation do not match");

        // Hash new password
        var newPasswordHash = passwordHasher.Hash(request.NewPassword);
        var hashedPassword = HashedPassword.Create(newPasswordHash);

        user.UpdatePassword(hashedPassword);
        userRepository.Update(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
