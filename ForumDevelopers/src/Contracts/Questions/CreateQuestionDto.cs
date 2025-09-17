namespace Contracts.Questions;

public record CreateQuestionDto(string Title, string Text, string Body, Guid UserId, Guid[] TagIds);