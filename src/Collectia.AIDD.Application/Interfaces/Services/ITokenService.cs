using Collectia.AIDD.Domain.Entities;

namespace Collectia.AIDD.Application.Interfaces.Services;

public interface ITokenService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    Guid? ValidateToken(string token);
}
