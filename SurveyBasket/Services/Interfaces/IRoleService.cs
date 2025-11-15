using SurveyBasket.Contracts.Roles;

namespace SurveyBasket.Services.Interfaces;

public interface IRoleService
{
    Task<IEnumerable<RoleResponse>> GetAllAsync(bool includeDisable, CancellationToken cancellationToken);
    Task<Result<RoleDetailResponse>> GetAsync(string id);
    Task<Result<RoleDetailResponse>> AddAsync(RoleRequest request , CancellationToken cancellationToken);
    Task<Result> UpdateAsync(string id, RoleRequest request , CancellationToken cancellationToken);
    Task<Result> ToggleStatusAsync(string id);
}