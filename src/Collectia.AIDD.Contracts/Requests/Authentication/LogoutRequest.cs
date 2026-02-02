namespace Collectia.AIDD.Contracts.Requests.Authentication;

public class LogoutRequest
{
    public string RefreshToken { get; set; } = string.Empty;
}
