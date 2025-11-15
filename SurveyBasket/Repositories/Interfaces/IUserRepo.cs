using SurveyBasket.Contracts.Users;

namespace SurveyBasket.Repositories.Interfaces;

public interface IUserRepo
{
    Task<IEnumerable<UserResponse>> GetAllAsync(CancellationToken cancellationToken = default);
    Task RemoveUserRolesAsync(string userId, CancellationToken cancellationToken = default);
    Task UpdateProfileAsync(string userId, string firstName, string lastName, CancellationToken cancellationToken = default);
}
