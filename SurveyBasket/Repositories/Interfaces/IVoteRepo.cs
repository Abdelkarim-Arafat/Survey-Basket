namespace SurveyBasket.Repositories.Interfaces;

public interface IVoteRepo
{
    Task<bool> IsExistAsync(int pollId, string userId, CancellationToken cancellationToken);
    Task AddAsync(Vote vote, CancellationToken cancellationToken);
}
