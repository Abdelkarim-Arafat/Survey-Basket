using SurveyBasket.Contracts.Votes;
using SurveyBasket.Repositories.Interfaces;
using SurveyBasket.Services.Interfaces;

namespace SurveyBasket.Services;

public class VoteService(IQuestionRepo questionRepo,
    IVoteRepo voteRepo,
    IPollRepo pollRepo) : IVoteService
{
    private readonly IQuestionRepo _questionRepo = questionRepo;
    private readonly IVoteRepo _voteRepo = voteRepo;
    private readonly IPollRepo _pollRepo = pollRepo;

    public async Task<Result> AddAsync(int pollId, string userId, VoteRequest request, CancellationToken cancellationToken = default)
    {
        var hasVote = await _voteRepo.IsExistAsync(pollId, userId, cancellationToken);

        if (hasVote)
            return Result.Failure(VoteErrors.DuplicatedVote);

        var pollIsExists = await _pollRepo.IsExistAsync(pollId, cancellationToken);

        if (!pollIsExists)
            return Result.Failure(PollErrors.PollNotFound);

        var availableQuestions = await _questionRepo.GetAvailableQuestionsIdsAsync(pollId, cancellationToken);

        if (!request.Answers.Select(x => x.QuestionId).SequenceEqual(availableQuestions))
            return Result.Failure(VoteErrors.InvalidQuestions);

        var vote = new Vote
        {
            PollId = pollId,
            UserId = userId,
            VoteAnswers = request.Answers.Adapt<IEnumerable<VoteAnswer>>().ToList()
        };

        await _voteRepo.AddAsync(vote, cancellationToken);

        return Result.Success();
    }
}