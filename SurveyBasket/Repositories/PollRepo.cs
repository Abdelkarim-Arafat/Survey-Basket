using SurveyBasket.Repositories.Interfaces;

namespace SurveyBasket.Repositories;

public class PollRepo(ApplicationDbContext context) : IPollRepo
{
    private readonly ApplicationDbContext _context = context;

    public async Task<List<PollResponse>> GetAllAsync(CancellationToken cancellationToken)
        => await _context.Polls
            .AsNoTracking()
            .ProjectToType<PollResponse>()
            .ToListAsync(cancellationToken);

    public async Task<List<PollResponse>> GetCurrentAsyncV1(CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        return await _context.Polls
            .Where(x => x.IsPublished && x.StartsAt <= today && x.EndsAt >= today)
            .AsNoTracking()
            .ProjectToType<PollResponse>()
            .ToListAsync(cancellationToken);
    }

    public async Task<List<PollResponseV2>> GetCurrentAsyncV2(CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        return await _context.Polls
            .Where(x => x.IsPublished && x.StartsAt <= today && x.EndsAt >= today)
            .AsNoTracking()
            .ProjectToType<PollResponseV2>()
            .ToListAsync(cancellationToken);
    }

    public async Task<Poll?> GetByIdAsync(int id, CancellationToken cancellationToken)
        => await _context.Polls
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<bool> TitleExistsAsync(string title, int excludeId , CancellationToken cancellationToken)
        => await _context.Polls
            .AnyAsync(x => x.Title == title && x.Id != excludeId, cancellationToken);

    public async Task AddAsync(Poll poll, CancellationToken cancellationToken)
    {
        await _context.AddAsync(poll, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Poll poll, CancellationToken cancellationToken)
    {
        _context.Update(poll);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Poll poll, CancellationToken cancellationToken)
    {
        _context.Remove(poll);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> IsExistAsync(int pollId , CancellationToken cancellationToken)
        => await _context.Polls.AnyAsync(x => x.Id == pollId && x.IsPublished 
        && x.StartsAt <= DateOnly.FromDateTime(DateTime.UtcNow) 
        && x.EndsAt >= DateOnly.FromDateTime(DateTime.UtcNow), cancellationToken);

    public async Task<PollVotesResponse?> GetPollVotesAsync(int pollId, CancellationToken cancellationToken)
         => await _context.Polls
            .Where(x => x.Id == pollId)
            .Select(x => new PollVotesResponse(
                x.Title,
                x.Votes.Select(v => new VoteResponse(
                    $"{v.User.FirstName} {v.User.LastName}",
                    v.SubmittedOn,
                    v.VoteAnswers.Select(a => new QuestionAnswerResponse(
                        a.Question.Content,
                        a.Answer.Content
                    ))
                ))
            ))
            .SingleOrDefaultAsync(cancellationToken);


    public async Task<IEnumerable<VotesPerDayResponse>> GetVotesPerDayAsync(int pollId, CancellationToken cancellationToken)
         => await _context.Votes
            .Where(x => x.PollId == pollId)
            .GroupBy(x => new { Date = DateOnly.FromDateTime(x.SubmittedOn) })
            .Select(g => new VotesPerDayResponse(
                g.Key.Date,
                g.Count()
            ))
            .ToListAsync(cancellationToken);

    public async Task<IEnumerable<VotesPerQuestionResponse>> GetVotesPerQuestionAsync(int pollId, CancellationToken cancellationToken)
        => await _context.VoteAnswers
            .Where(x => x.Vote.PollId == pollId)
            .Select(x => new VotesPerQuestionResponse(
                x.Question.Content,
                x.Question.Votes
                    .GroupBy(a => new { AnswerId = a.Answer.Id, a.Answer.Content })
                    .Select(g => new VotesPerAnswerResponse(
                        g.Key.Content,
                        g.Count()
                    ))
            ))
            .ToListAsync(cancellationToken);


    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
