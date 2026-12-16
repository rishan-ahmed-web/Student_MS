using FluentValidation;
using StudentMS.Application.DTOs.Departments;

namespace StudentMS.Application.Validators;

public class CreateDepartmentDtoValidator : AbstractValidator<CreateDepartmentDto>
{
    public CreateDepartmentDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Department name is required.")
            .MaximumLength(100);

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Department code is required.")
            .MaximumLength(10)
            .Matches(@"^[A-Za-z0-9\-]+$").WithMessage("Code can contain only letters, digits and hyphen.");
    }
}
