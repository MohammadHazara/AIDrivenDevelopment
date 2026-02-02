namespace Collectia.AIDD.Contracts.Requests.Users;

public class ChangeRoleRequest
{
    public string Role { get; set; } = string.Empty; // "Admin", "Manager", "User"
}
