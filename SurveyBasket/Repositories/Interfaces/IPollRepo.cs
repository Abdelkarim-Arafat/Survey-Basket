namespace SurveyBasket.Repositories.Interfaces;

public interface IPollRepo
{
    Task<PollVotesResponse?> GetPollVotesAsync(int pollId, CancellationToken cancellationToken);
    Task<bool> IsExistAsync(int pollId, CancellationToken cancellationToken);
    Task<List<PollResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<List<PollResponse>> GetCurrentAsyncV1(CancellationToken cancellationToken);
    Task<List<PollResponseV2>> GetCurrentAsyncV2(CancellationToken cancellationToken);
    Task<Poll?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<bool> TitleExistsAsync(string title, int excludeId , CancellationToken cancellationToken);
    Task AddAsync(Poll poll, CancellationToken cancellationToken);
    Task UpdateAsync(Poll poll, CancellationToken cancellationToken);
    Task DeleteAsync(Poll poll, CancellationToken cancellationToken);
    Task<IEnumerable<VotesPerQuestionResponse>> GetVotesPerQuestionAsync(int pollId, CancellationToken cancellationToken);
    Task<IEnumerable<VotesPerDayResponse>> GetVotesPerDayAsync(int pollId, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
