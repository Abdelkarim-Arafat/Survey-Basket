namespace SurveyBasket.Repositories.Interfaces;

public interface IRoleRepo
{
    Task<IEnumerable<string?>> GetRolePermissionsAsync(string roleId, CancellationToken cancellationToken);
    Task<IEnumerable<string>> GetUserPermissionsAsync(IEnumerable<string> userRoles, CancellationToken cancellationToken);
    Task AddPermissionsAsync(IEnumerable<IdentityRoleClaim<string>> permissions, CancellationToken cancellationToken);
    Task RemovePermissionsAsync(string roleId, IEnumerable<string> permissionsToRemove, CancellationToken cancellationToken);
}
