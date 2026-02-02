using Collectia.AIDD.Application.Common;
using Collectia.AIDD.Application.Interfaces.Repositories;
using Collectia.AIDD.Shared.Common;
using Collectia.AIDD.Domain.ValueObjects;
using MediatR;

namespace Collectia.AIDD.Application.UseCases.Authentication.Commands;

public record LogoutCommand : IRequest<Result>
{
    public string RefreshToken { get; init; } = string.Empty;
}

public class LogoutCommandHandler : IRequestHandler<LogoutCommand, Result>
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUnitOfWork _unitOfWork;

    public LogoutCommandHandler(
        IRefreshTokenRepository refreshTokenRepository,
        IUnitOfWork unitOfWork)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        LogoutCommand request,
        CancellationToken cancellationToken)
    {
        var refreshToken = await _refreshTokenRepository.GetByTokenAsync(request.RefreshToken, cancellationToken);
        if (refreshToken == null)
            return Result.Failure("Invalid refresh token");

        var revokeResult = refreshToken.Revoke();
        if (revokeResult.IsFailure)
            return revokeResult;

        _refreshTokenRepository.Update(refreshToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
