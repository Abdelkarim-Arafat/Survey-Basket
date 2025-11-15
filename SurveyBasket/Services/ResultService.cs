using SurveyBasket.Repositories.Interfaces;
using SurveyBasket.Services.Interfaces;

namespace SurveyBasket.Services;

public class ResultService(IPollRepo pollRepo) : IResultService
{
    private readonly IPollRepo _pollRepo = pollRepo;

    public async Task<Result<PollVotesResponse>> GetPollVotesAsync(int pollId, CancellationToken cancellationToken = default)
    {
        var pollVotes = await _pollRepo.GetPollVotesAsync(pollId, cancellationToken);

        return pollVotes is null
            ? Result.Failure<PollVotesResponse>(PollErrors.PollNotFound)
            : Result.Success(pollVotes);
    }

    public async Task<Result<IEnumerable<VotesPerDayResponse>>> GetVotesPerDayAsync(int pollId, CancellationToken cancellationToken = default)
    {
        var pollIsExists = await _pollRepo.IsExistAsync(pollId, cancellationToken);

        if (!pollIsExists)
            return Result.Failure<IEnumerable<VotesPerDayResponse>>(PollErrors.PollNotFound);

        var votesPerDay = await _pollRepo.GetVotesPerDayAsync(pollId, cancellationToken);

        return Result.Success(votesPerDay);
    }

    public async Task<Result<IEnumerable<VotesPerQuestionResponse>>> GetVotesPerQuestionAsync(int pollId, CancellationToken cancellationToken = default)
    {
        var pollIsExists = await _pollRepo.IsExistAsync(pollId , cancellationToken);

        if (!pollIsExists)
            return Result.Failure<IEnumerable<VotesPerQuestionResponse>>(PollErrors.PollNotFound);

        var votesPerQuestion = await _pollRepo.GetVotesPerQuestionAsync (pollId, cancellationToken);

        return Result.Success<IEnumerable<VotesPerQuestionResponse>>(votesPerQuestion);
    }
}