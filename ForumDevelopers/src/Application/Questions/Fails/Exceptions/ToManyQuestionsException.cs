using Application.Exceptions;
using Shared;

namespace Application.Questions.Fails.Exceptions;

public class ToManyQuestionsException : BadRequestException
{
    public ToManyQuestionsException()
    : base([Errors.Questions.ToManyQuestions()])
    {
    }
}