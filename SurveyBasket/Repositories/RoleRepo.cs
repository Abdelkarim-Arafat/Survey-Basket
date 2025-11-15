using SurveyBasket.Repositories.Interfaces;

namespace SurveyBasket.Repositories;

public class RoleRepo(ApplicationDbContext context): IRoleRepo
{
    private readonly ApplicationDbContext _context = context;

    public async Task<IEnumerable<string>> GetUserPermissionsAsync(IEnumerable<string> userRoles , CancellationToken cancellationToken)
        => await _context.Roles
            .Join(_context.RoleClaims,
                role => role.Id,
                claim => claim.RoleId,
                (role, claim) => new { role, claim }
            )
            .Where(x => userRoles.Contains(x.role.Name!))
            .Select(x => x.claim.ClaimValue!)
            .Distinct()
            .ToListAsync(cancellationToken);

    public async Task<IEnumerable<string?>> GetRolePermissionsAsync(string roleId, CancellationToken cancellationToken)
        =>   await _context.RoleClaims
                .Where(x => x.RoleId == roleId && x.ClaimType == Permissions.Type)
                .Select(x => x.ClaimValue)
                .ToListAsync(cancellationToken);

    public async Task AddPermissionsAsync(IEnumerable<IdentityRoleClaim<string>> permissions, CancellationToken cancellationToken)
    {
        await _context.AddRangeAsync(permissions, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task RemovePermissionsAsync(string roleId, IEnumerable<string> permissionsToRemove, CancellationToken cancellationToken)
    {
        await _context.RoleClaims
            .Where(x => x.RoleId == roleId &&
                        permissionsToRemove.Contains(x.ClaimValue) &&
                        x.ClaimType == Permissions.Type)
            .ExecuteDeleteAsync(cancellationToken);
    }
}