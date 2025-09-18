using Application.Database;
using Application.Questions;
using Domain.Questions;
using Npgsql;
using Dapper;

namespace Infrastructure.PostgreSQL.Repositories;

public class QuestionsSqlRepository : IQuestionsRepository
{
    private readonly ISqlConnectionFactory _sqlConnectionFactory;

    public QuestionsSqlRepository(ISqlConnectionFactory sqlConnectionFactory)
    {
        _sqlConnectionFactory = sqlConnectionFactory;
    }
    
    public async Task<Guid> AddAsync(Question question, CancellationToken cancellationToken)
    {
        const string sql = """
                           INSERT INTO questions(id, title, text, user_id, photo_id, tags, status)
                           VALUES (@Id, @Title, @Text, @UserId, @PhotoId, @Tags, @Status)
                           """;
        using var connection = _sqlConnectionFactory.Create();

        await connection.ExecuteAsync(sql, new
        {
            Id = question.Id,
            Title = question.Title,
            Text = question.Text,
            UserId = question.UserId,
            PhotoId = question.PhotoId,
            Tags = question.Tags.ToArray(),
            Status = question.Status,
        });

        return question.Id;
    }

    public async Task<Guid> UpdateAsync(Question question, CancellationToken cancellationToken)
    {
        return Guid.NewGuid();
    }

    public async Task<Guid> DeleteAsync(Guid questionId, CancellationToken cancellationToken)
    {
        return Guid.NewGuid();
    }

    public async Task<Question> GetByIdAsync(Guid questionId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException("fd");
    }

    public async Task<int> GetOpenUserQuestionsAsync(Guid userId, CancellationToken cancellationToken)
    {
        return 0;
    }
}