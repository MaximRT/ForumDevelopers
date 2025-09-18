using Shared;

namespace Application.Questions.Fails;

public partial class Errors
{
    public static class Questions
    {
        public static Error ToManyQuestions()
            => Error.Failure("question.too.many", "Пользователь не может открыть более трех вопросов.");
    }
}