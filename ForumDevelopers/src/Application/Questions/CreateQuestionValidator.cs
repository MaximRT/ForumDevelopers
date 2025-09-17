using Contracts.Questions;
using FluentValidation;

namespace Application.Questions;

public class CreateQuestionValidator : AbstractValidator<CreateQuestionDto>
{
    public CreateQuestionValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(500).WithMessage("Заголовок не может быть пустым и больше 500 символов");

        RuleFor(x => x.Text).NotEmpty().MaximumLength(5000).WithMessage("Текс вопроса слишком длинный");

        RuleFor(x => x.UserId).NotEmpty().WithMessage("Идентификатор пользователя не может быть пустым");
    }
}