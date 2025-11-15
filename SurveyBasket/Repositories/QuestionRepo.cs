using Microsoft.EntityFrameworkCore;
using SurveyBasket.Repositories.Interfaces;
using System.Reflection.Metadata.Ecma335;

namespace SurveyBasket.Repositories;

public class QuestionRepo(ApplicationDbContext context): IQuestionRepo
{
    private readonly ApplicationDbContext _context = context;

    public async Task<IEnumerable<int>> GetAvailableQuestionsIdsAsync(int pollId , CancellationToken cancellationToken)
        => await _context.Questions
            .Where(x => x.PollId == pollId && x.IsActive)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

    public Task<IQueryable<Question>> GetQuestionsQueryAsync(int pollId)
    {
        var query = _context.Questions
            .Where(x => x.PollId == pollId)
            .Include(x => x.Answers)
            .AsNoTracking();

        return Task.FromResult(query);
    }

    public async Task<Question?> GetByIdAsync(int pollId, int id, CancellationToken cancellationToken)
        => await _context.Questions
            .Include(x => x.Answers)
            .SingleOrDefaultAsync(x => x.PollId == pollId && x.Id == id, cancellationToken);

    public async Task<bool> QuestionContentExistsAsync(int pollId , string content , int questionId , CancellationToken cancellationToken)
        => await _context.Questions
                .AnyAsync(x => x.PollId == pollId
                        && x.Id != questionId
                        && x.Content == content
                        && x.IsActive,
                        cancellationToken);
    public async Task AddAsync(Question question, CancellationToken cancellationToken)
    {
        await _context.AddAsync(question, cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
