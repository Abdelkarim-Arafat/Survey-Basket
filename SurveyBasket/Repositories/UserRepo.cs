using SurveyBasket.Contracts.Users;
using SurveyBasket.Repositories.Interfaces;

namespace SurveyBasket.Repositories;

public class UserRepo(ApplicationDbContext context) : IUserRepo
{
    private readonly ApplicationDbContext _context = context;

    public async Task<IEnumerable<UserResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await (from u in _context.Users
                      join ur in _context.UserRoles
                      on u.Id equals ur.UserId
                      join r in _context.Roles
                      on ur.RoleId equals r.Id into roles
                      where !roles.Any(x => x.Name == DefaultRoles.Member.Name)
                      select new
                      {
                          u.Id,
                          u.FirstName,
                          u.LastName,
                          u.Email,
                          u.IsDisabled,
                          Roles = roles.Select(x => x.Name!).ToList()
                      })
               .GroupBy(u => new { u.Id, u.FirstName, u.LastName, u.Email, u.IsDisabled })
               .Select(u => new UserResponse(
                   u.Key.Id,
                   u.Key.FirstName,
                   u.Key.LastName,
                   u.Key.Email,
                   u.Key.IsDisabled,
                   u.SelectMany(x => x.Roles)
               ))
               .ToListAsync(cancellationToken);
    }

    public async Task RemoveUserRolesAsync(string userId, CancellationToken cancellationToken = default)
    {
        await _context.UserRoles
            .Where(x => x.UserId == userId)
            .ExecuteDeleteAsync(cancellationToken);

    }

    public async Task UpdateProfileAsync(string userId, string firstName, string lastName, CancellationToken cancellationToken = default)
    {
        await _context.Users
            .Where(x => x.Id == userId)
            .ExecuteUpdateAsync(setters =>
                setters
                    .SetProperty(x => x.FirstName, firstName)
                    .SetProperty(x => x.LastName, lastName)
            );
    }
}
