namespace SurveyBasket.Repositories.Interfaces;

public interface IQuestionRepo
{
    Task<IEnumerable<int>> GetAvailableQuestionsIdsAsync(int pollId, CancellationToken cancellationToken);
    Task<IQueryable<Question>> GetQuestionsQueryAsync(int pollId);

    Task<Question?> GetByIdAsync(int pollId, int id, CancellationToken cancellationToken);

    Task<bool> QuestionContentExistsAsync(int pollId, string content, int questionId , CancellationToken cancellationToken);

    Task AddAsync(Question question, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
