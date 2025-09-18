using Application.Exceptions;
using Shared;

namespace Application.Questions.Fails.Exceptions;

public class QuestionNotFoundException : NotFoundException
{
    protected QuestionNotFoundException(Error[] errors)
        : base(errors)
    {
    }
}