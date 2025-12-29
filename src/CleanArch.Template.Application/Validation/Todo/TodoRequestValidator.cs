using CleanArch.Template.Application.Dtos.Todo;
using CleanArch.Template.Domain.Todos;
using FluentValidation;

namespace CleanArch.Template.Application.Validation.Todo;

internal sealed class TodoRequestValidator : AbstractValidator<TodoRequest>
{
    public TodoRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MinimumLength(TodoItem.TitleMinLength)
            .MaximumLength(TodoItem.TitleMaxLength);
    }
}
