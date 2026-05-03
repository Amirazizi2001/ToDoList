using FluentValidation;
using ToDoList.Application.Dtos;

namespace ToDoList.Application.Validators;

public class CreateUserTaskDtoValidator:AbstractValidator<CreateUserTaskDto>
{
    public CreateUserTaskDtoValidator()
    {
        RuleFor(ut => ut.Title)
            .NotEmpty().
            WithMessage("موضوع الزامی می باشد")
            .MaximumLength(100)
            .WithMessage("موضوع حداکثر 100 کاراکتر باشد");

        RuleFor(ut => ut.Description)
            .NotEmpty()
            .WithMessage("توضیحات الزامی می باشد")
            .MaximumLength(900)
            .WithMessage("توضیحات حداکثر 900 کاراکتر باشد");
        RuleFor(ut=>ut.IsCompleted)
            .NotEmpty()
            .WithMessage("وضعیت الزامی می باشد");

        RuleFor(ut => ut.DueDate)
            .NotEmpty()
            .WithMessage("تاریخ انجام الزامی می باشد");


    }
}
