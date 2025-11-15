using Microsoft.EntityFrameworkCore;
using SurveyBasket.Repositories.Interfaces;

namespace SurveyBasket.Repositories;

public class VoteRepo(ApplicationDbContext context): IVoteRepo
{
    private readonly ApplicationDbContext _context = context;

    public async Task<bool> IsExistAsync(int pollId , string userId , CancellationToken cancellationToken)
        => await _context.Votes.AnyAsync(x => x.PollId == pollId && x.UserId == userId, cancellationToken);

    public async Task AddAsync(Vote vote, CancellationToken cancellationToken)
    {
        await _context.Votes.AddAsync(vote, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
